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
    protected override string ContentType => TranslatableResources.StoreThemeJsonTemplate;
    
    public Task<PollingResult> PollUpdated(PollingContext context) => PollTranslatableResourceDigests(context);
    
    public override async Task<SearchContentResponse> Search(
        SearchContentRequest input,
        bool firstPageOnly = false,
        CancellationToken token = default)
    {
        var result = await base.Search(input, firstPageOnly, token);

        // Data handler doesn't need dates
        if (firstPageOnly || result.Items.Count == 0)
            return result;

        // Translatable resources have no dates. We need to take them from live theme template files
        var files = await GetTemplateFiles(token);
        var items = result.Items
            .Select(x => new ContentItemEntity(x.ContentId, x.ContentType, x.Name, GetUpdatedAt(files, x.ContentId)))
            .Where(x => x.UpdatedAt.IsInRange(input.UpdatedAfter, input.UpdatedBefore))
            .ToList();

        return new(items);
    }
    
    private async Task<List<ThemeFileEntity>> GetTemplateFiles(CancellationToken token)
    {
        var themeId = await Client.GetLiveThemeId();
        if (themeId is null)
            return [];

        var files = await Client.Paginate<ThemeFileEntity, ThemeFilesResponse>(
            GraphQlQueries.ThemeFiles,
            new Dictionary<string, object> { ["id"] = themeId },
            cancellationToken: token);

        return files.Where(x => x.Filename.StartsWith("templates/", StringComparison.Ordinal)).ToList();
    }
    
    private static DateTime? GetUpdatedAt(List<ThemeFileEntity> files, string resourceId)
    {
        // "gid://shopify/OnlineStoreThemeJsonTemplate/product.x?theme_id=1" -> "templates/product.x.json"
        string name = new Uri(resourceId).AbsolutePath.Split('/', 3)[2];
        string fileName = $"templates/{Uri.UnescapeDataString(name)}.json";
        
        return files.FirstOrDefault(x => x.Filename == fileName)?.UpdatedAt;
    }
}