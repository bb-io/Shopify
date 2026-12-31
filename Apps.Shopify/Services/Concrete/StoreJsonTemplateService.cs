using Apps.Shopify.Constants;
using Apps.Shopify.Constants.GraphQL;
using Apps.Shopify.Extensions;
using Apps.Shopify.Models.Entities.Content;
using Apps.Shopify.Models.Entities.Theme;
using Apps.Shopify.Models.Request.Content;
using Apps.Shopify.Models.Response.Content;
using Apps.Shopify.Models.Response.Theme;
using Apps.Shopify.Services.Base;
using Apps.Shopify.Services.Models;
using Blackbird.Applications.Sdk.Common.Invocation;

namespace Apps.Shopify.Services.Concrete;

public class StoreJsonTemplateService(InvocationContext invocationContext) 
    : BaseTranslatableResourceContentService(invocationContext), IPollingContentService
{
    private const string Folder = "templates/";
    private const string Extension = ".json";
    
    protected override string ContentType => TranslatableResources.StoreThemeJsonTemplate;
    
    public Task<PollingResult> PollUpdated(PollingContext context) => this.PollBySearch(context);
    
    public override async Task<SearchContentResponse> Search(
        SearchContentRequest input,
        bool firstPageOnly = false,
        CancellationToken token = default)
    {
        // Data handler doesn't need dates
        if (firstPageOnly)
            return await base.Search(input, firstPageOnly, token);

        var (themeId, files) = await GetTemplateFiles(token);
        if (themeId is null)
            return new([]);

        return input.UpdatedAfter is null && input.UpdatedBefore is null
            ? await SearchAll(input, files, token)
            : await SearchChanged(input, themeId, files);
    }
    
    // No date filter: list all templates and attach their file dates
    private async Task<SearchContentResponse> SearchAll(SearchContentRequest input, List<ThemeFileEntity> files, CancellationToken token)
    {
        var result = await base.Search(input, false, token);

        return new(result.Items
            .Select(x => new ContentItemEntity(x.ContentId, x.ContentType, x.Name, GetUpdatedAt(files, x.ContentId)))
            .ToList());
    }
    
    // Date filter: start from the changed files so unchanged templates are never fetched
    private async Task<SearchContentResponse> SearchChanged(SearchContentRequest input, string themeId, List<ThemeFileEntity> files)
    {
        var changedIds = files
            .Where(x => ((DateTime?)x.UpdatedAt).IsInRange(input.UpdatedAfter, input.UpdatedBefore))
            .Select(x => ToResourceId(x.Filename, themeId.GetShopifyItemId()))
            .ToList();

        if (changedIds.Count == 0)
            return new([]);

        // Shopify only returns templates that have translatable content
        var resources = await ResourceService.GetResourcesByIds(changedIds);

        return new(resources
            .Where(x => x.HasContent() && x.MatchesSearch(input.NameContains))
            .Select(x => new ContentItemEntity(x.ResourceId, ContentType, x.GetDisplayName(), GetUpdatedAt(files, x.ResourceId)))
            .ToList());
    }
    
    private async Task<(string? ThemeId, List<ThemeFileEntity> Files)> GetTemplateFiles(CancellationToken token)
    {
        var themeId = await Client.GetLiveThemeId();
        if (themeId is null)
            return (null, []);

        var files = await Client.Paginate<ThemeFileEntity, ThemeFilesResponse>(
            GraphQlQueries.ThemeFiles,
            new Dictionary<string, object> { ["id"] = themeId },
            cancellationToken: token);

        var templates = files
            .Where(x => x.Filename.StartsWith(Folder, StringComparison.Ordinal) && x.Filename.EndsWith(Extension, StringComparison.Ordinal))
            .ToList();
        
        return (themeId, templates);
    }
    
    private static DateTime? GetUpdatedAt(List<ThemeFileEntity> files, string resourceId)
    {
        // "gid://shopify/OnlineStoreThemeJsonTemplate/product.x?theme_id=1" -> "templates/product.x.json"
        string name = Uri.UnescapeDataString(new Uri(resourceId).AbsolutePath.Split('/', 3)[2]);
        string fileName = $"{Folder}{name}{Extension}";

        return files.FirstOrDefault(x => x.Filename == fileName)?.UpdatedAt;
    }

    // "templates/product.x.json" -> "gid://shopify/OnlineStoreThemeJsonTemplate/product.x?theme_id=1"
    private static string ToResourceId(string filename, string themeId)
    {
        string name = filename[Folder.Length..^Extension.Length];
        return $"gid://shopify/OnlineStoreThemeJsonTemplate/{name}?theme_id={themeId}";
    }
}