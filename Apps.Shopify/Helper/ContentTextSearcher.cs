using System.Net;
using System.Text.RegularExpressions;
using Apps.Shopify.Constants;
using Apps.Shopify.Extensions;
using Apps.Shopify.Invocables;
using Apps.Shopify.Models.Entities.Content;
using Apps.Shopify.Models.Entities.Resource;
using Apps.Shopify.Services;
using Blackbird.Applications.Sdk.Common.Invocation;

namespace Apps.Shopify.Helper;

public partial class ContentTextSearcher(InvocationContext invocationContext) : ShopifyInvocable(invocationContext)
{
    private readonly TranslatableResourceService _resourceService = new(invocationContext);
    
    // Theme content split into smaller resources (Shopify only exposes them for the live theme)
    private static readonly HashSet<string> ThemeContentTypes =
    [
        TranslatableResources.StoreThemeJsonTemplate,
        TranslatableResources.StoreThemeAppEmbed,
        TranslatableResources.StoreThemeLocaleContent,
        TranslatableResources.StoreThemeSectionGroup,
        TranslatableResources.StoreThemeSettingsCategory,
        TranslatableResources.StoreThemeSettingsDataSection
    ];

    public async Task<List<ContentItemEntity>> Search(string text, List<string>? contentTypes, string? themeId)
    {
        themeId ??= await Client.GetLiveThemeId();

        var types = contentTypes?.Count > 0
            ? contentTypes.Select(TranslatableResources.Normalize).Distinct()
            : TranslatableResources.SupportedContentTypes.Where(x => x != TranslatableResources.Metafield);

        var items = new List<ContentItemEntity>();
        foreach (var type in types)
        {
            var resources = await ListResources(type, themeId);
            items.AddRange(resources
                .Where(x => ContainsText(x, text))
                .Select(x => new ContentItemEntity(x.ResourceId, type, x.GetDisplayName())));
        }

        return items;
    }

    private async Task<IEnumerable<TranslatableResourceEntity>> ListResources(string contentType, string? themeId)
    {
        // A whole theme is one huge resource so fetch only the one we need instead of listing all themes
        if (contentType == TranslatableResources.Theme)
        {
            if (themeId is null)
                return [];

            var theme = await _resourceService.GetResourceSourceContent(themeId);
            return [theme.TranslatableResource];
        }

        var resources = await _resourceService.ListSourceResources(TranslatableResources.GetApiType(contentType));

        return ThemeContentTypes.Contains(contentType) && themeId != null
            ? resources.Where(x => BelongsToTheme(x.ResourceId, themeId.GetShopifyItemId()))
            : resources;
    }

    // "...?theme_id=123" for templates and section groups, ".../123" for locale content and settings
    private static bool BelongsToTheme(string resourceId, string themeId)
    {
        return resourceId.Contains($"theme_id={themeId}") || resourceId.EndsWith($"/{themeId}");
    }

    // Strip HTML so "Add <strong>to</strong> cart" still matches "Add to cart"
    private static bool ContainsText(TranslatableResourceEntity resource, string text)
    {
        return resource.TranslatableContent.Any(x => 
            x.Value != null && 
            WebUtility.HtmlDecode(HtmlTagRegex().Replace(x.Value, string.Empty)).Contains(text, StringComparison.OrdinalIgnoreCase));
    }

    [GeneratedRegex("<[^>]+>", RegexOptions.Compiled)]
    private static partial Regex HtmlTagRegex();
}