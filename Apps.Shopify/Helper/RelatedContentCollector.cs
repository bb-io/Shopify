using System.Text.RegularExpressions;
using Apps.Shopify.Constants;
using Apps.Shopify.Constants.GraphQL;
using Apps.Shopify.Extensions;
using Apps.Shopify.Invocables;
using Apps.Shopify.Models.Entities.Content;
using Apps.Shopify.Models.Entities.Resource;
using Apps.Shopify.Models.Entities.Theme;
using Apps.Shopify.Models.Response.Theme;
using Apps.Shopify.Models.Response.TranslatableResource;
using Blackbird.Applications.Sdk.Common.Exceptions;
using Blackbird.Applications.Sdk.Common.Invocation;
using GraphQL;

namespace Apps.Shopify.Helper;

public class RelatedContentCollector(InvocationContext invocationContext) : ShopifyInvocable(invocationContext)
{
    private const int MaxDepth = 3;

    private static readonly Regex GidRegex = new(@"gid://shopify/\w+/\d+", RegexOptions.Compiled);

    private static readonly string[] TemplateTypes = ["Product", "Collection", "Page", "Article", "Blog"];

    // Shopify GID type -> our content type
    private static readonly Dictionary<string, string> ContentTypes = new()
    {
        ["Product"] = TranslatableResources.Product,
        ["Collection"] = TranslatableResources.Collection,
        ["Page"] = TranslatableResources.Page,
        ["Article"] = TranslatableResources.Article,
        ["Blog"] = TranslatableResources.Blog,
        ["Metafield"] = TranslatableResources.Metafield,
        ["Metaobject"] = TranslatableResources.Metaobject,
        ["MediaImage"] = TranslatableResources.MediaImage,
        ["OnlineStoreThemeJsonTemplate"] = TranslatableResources.StoreThemeJsonTemplate
    };

    public async Task<List<ContentItemEntity>> Collect(string rootId)
    {
        var root = await GetNode(rootId) ?? 
                   throw new PluginMisconfigurationException($"Could not find content {rootId}. Please check the input");

        var found = new List<string> { rootId };
        await CollectReferences(root, 0, found);

        var templateId = await FindTemplateId(rootId, root.TemplateSuffix);
        if (templateId != null)
            found.Add(templateId);

        return await ToContentItems(found.Where(x => ContentTypes.ContainsKey(GetGidType(x))).ToList());
    }

    private async Task CollectReferences(RelatedNodeEntity node, int depth, List<string> found)
    {
        foreach (var reference in GetReferences(node).Where(x => !found.Contains(x)))
        {
            found.Add(reference);

            // Only metaobjects are followed = following products or collections would crawl the whole store
            if (GetGidType(reference) != "Metaobject" || depth >= MaxDepth)
                continue;

            var child = await GetNode(reference);
            if (child != null)
                await CollectReferences(child, depth + 1, found);
        }
    }

    private static IEnumerable<string> GetReferences(RelatedNodeEntity node)
    {
        var metafields = node.Metafields?.Nodes.ToList() ?? [];
        var fields = node.Fields ?? [];
        var images = (node.Media?.Nodes ?? []).Where(x => x.MediaContentType == "IMAGE").Select(x => x.Id);
        
        return metafields
            .Select(x => x.Id!)
            .Concat(metafields.Concat(fields).SelectMany(ExtractGids))
            .Concat(images);
    }

    private static IEnumerable<string> ExtractGids(ReferenceFieldEntity field)
    {
        return field.Type.Contains("reference") && field.Value != null
            ? GidRegex.Matches(field.Value).Select(x => x.Value)
            : [];
    }

    private async Task<string?> FindTemplateId(string rootId, string? templateSuffix)
    {
        var type = GetGidType(rootId);
        if (!TemplateTypes.Contains(type))
            return null;

        var themes = await Client.PaginateOnce<ThemeEntity, ThemesPaginationResponse>(
            GraphQlQueries.Themes,
            new() { ["roles"] = new[] { "MAIN" } });

        var themeId = themes.FirstOrDefault()?.Id.GetShopifyItemId();
        if (themeId is null)
            return null;

        var template = string.IsNullOrEmpty(templateSuffix) ? type.ToLower() : $"{type.ToLower()}.{templateSuffix}";
        return $"gid://shopify/OnlineStoreThemeJsonTemplate/{template}?theme_id={themeId}";
    }
    
    private async Task<List<ContentItemEntity>> ToContentItems(List<string> ids)
    {
        var resources = new Dictionary<string, TranslatableResourceEntity>();
        foreach (var chunk in ids.Chunk(250))
        {
            var variables = new Dictionary<string, object>
            {
                ["resourceIds"] = chunk,
                ["locale"] = string.Empty,
                ["outdated"] = false
            };

            var page = await Client.Paginate<TranslatableResourceEntity, TranslatableResourcesByIdsPaginationResponse>(
                GraphQlQueries.TranslatableResourcesByIds,
                variables);

            foreach (var resource in page.Where(x => x.HasContent()))
                resources[resource.ResourceId] = resource;
        }

        return ids
            .Where(resources.ContainsKey)
            .Select(id => new ContentItemEntity(id, ContentTypes[GetGidType(id)], resources[id].GetDisplayName()))
            .ToList();
    }

    private async Task<RelatedNodeEntity?> GetNode(string id)
    {
        var request = new GraphQLRequest { Query = GraphQlQueries.RelatedContent, Variables = new { id } };
        var response = await Client.ExecuteWithErrorHandling<RelatedNodeResponse>(request);
        return response.Node;
    }

    // "gid://shopify/Product/123" -> "Product"
    private static string GetGidType(string gid) => gid.Split('/')[3];
}