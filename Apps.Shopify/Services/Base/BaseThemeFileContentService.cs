using Apps.Shopify.Constants.GraphQL;
using Apps.Shopify.Extensions;
using Apps.Shopify.Models.Entities.Content;
using Apps.Shopify.Models.Entities.Theme;
using Apps.Shopify.Models.Request.Content;
using Apps.Shopify.Models.Response.Content;
using Apps.Shopify.Models.Response.Theme;
using Blackbird.Applications.Sdk.Common.Invocation;

namespace Apps.Shopify.Services.Base;

// Theme content whose translatable resources have no dates. The dates come from the live theme files
public abstract class BaseThemeFileContentService(InvocationContext invocationContext)
    : BaseTranslatableResourceContentService(invocationContext)
{
    private const string Extension = ".json";
    protected abstract string Folder { get; }
    protected abstract string GidType { get; }

    public override async Task<SearchContentResponse> Search(
        SearchContentRequest input,
        bool firstPageOnly = false,
        CancellationToken token = default)
    {
        // Data handler doesn't need dates
        if (firstPageOnly)
            return await base.Search(input, firstPageOnly, token);

        var (themeId, files) = await GetContentFiles(token);
        if (themeId is null)
            return new([]);

        return input.UpdatedAfter is null && input.UpdatedBefore is null
            ? await SearchAll(input, files, token)
            : await SearchChanged(input, themeId, files);
    }

    // No date filter: list all resources and attach their file dates
    private async Task<SearchContentResponse> SearchAll(SearchContentRequest input, List<ThemeFileEntity> files, CancellationToken token)
    {
        var result = await base.Search(input, false, token);

        return new(result.Items
            .Select(x => new ContentItemEntity(x.ContentId, x.ContentType, x.Name, GetUpdatedAt(files, x.ContentId)))
            .ToList());
    }

    // Date filter: start from the changed files so unchanged resources are never fetched
    private async Task<SearchContentResponse> SearchChanged(SearchContentRequest input, string themeId, List<ThemeFileEntity> files)
    {
        var changedIds = files
            .Where(x => ((DateTime?)x.UpdatedAt).IsInRange(input.UpdatedAfter, input.UpdatedBefore))
            .Select(x => ToResourceId(x.Filename, themeId.GetShopifyItemId()))
            .ToList();

        if (changedIds.Count == 0)
            return new([]);

        var resources = await ResourceService.GetResourcesByIds(changedIds);

        return new(resources
            .Where(x => x.HasContent() && x.MatchesSearch(input.NameContains))
            .Select(x => new ContentItemEntity(x.ResourceId, ContentType, x.GetDisplayName(), GetUpdatedAt(files, x.ResourceId)))
            .ToList());
    }

    private async Task<(string? ThemeId, List<ThemeFileEntity> Files)> GetContentFiles(CancellationToken token)
    {
        var themeId = await Client.GetLiveThemeId();
        if (themeId is null)
            return (null, []);

        var files = await Client.Paginate<ThemeFileEntity, ThemeFilesResponse>(
            GraphQlQueries.ThemeFiles,
            new Dictionary<string, object> { ["id"] = themeId },
            cancellationToken: token);

        var contentFiles = files
            .Where(x => x.Filename.StartsWith(Folder, StringComparison.Ordinal) && x.Filename.EndsWith(Extension, StringComparison.Ordinal))
            .ToList();

        return (themeId, contentFiles);
    }

    private DateTime? GetUpdatedAt(List<ThemeFileEntity> files, string resourceId)
    {
        // "gid://shopify/{GidType}/product.x?theme_id=1" -> "{Folder}product.x.json"
        string name = Uri.UnescapeDataString(new Uri(resourceId).AbsolutePath.Split('/', 3)[2]);
        string fileName = $"{Folder}{name}{Extension}";

        return files.FirstOrDefault(x => x.Filename == fileName)?.UpdatedAt;
    }

    // "{Folder}product.x.json" -> "gid://shopify/{GidType}/product.x?theme_id=1"
    private string ToResourceId(string filename, string themeId)
    {
        string name = filename[Folder.Length..^Extension.Length];
        return $"gid://shopify/{GidType}/{name}?theme_id={themeId}";
    }
}