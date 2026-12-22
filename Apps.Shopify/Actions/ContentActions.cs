using Apps.Shopify.Services;
using Apps.Shopify.Invocables;
using Apps.Shopify.HtmlConversion;
using Apps.Shopify.Models.Request.Content;
using Apps.Shopify.Models.Response.Content;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Actions;
using Blackbird.Applications.Sdk.Common.Exceptions;
using Blackbird.Applications.Sdk.Common.Invocation;
using Blackbird.Applications.SDK.Blueprints;
using Blackbird.Applications.SDK.Extensions.FileManagement.Interfaces;
using Apps.Shopify.Constants;
using Apps.Shopify.Extensions;
using Apps.Shopify.Helper;
using Apps.Shopify.Models.Identifiers;
using Apps.Shopify.Services.Models;

namespace Apps.Shopify.Actions;

[ActionList("Content")]
public class ContentActions(InvocationContext invocationContext, IFileManagementClient fileManagementClient) 
    : ShopifyInvocable(invocationContext)
{
    private readonly ContentServiceFactory _factory = new(invocationContext);

    [Action("Update primary locale content", Description = "Patch original store content from a translated file. Dry run is enabled by default")]
    public async Task<UpdatePrimaryLocaleContentResponse> UpdatePrimaryLocaleContent(
        [ActionParameter] UpdatePrimaryLocaleContentRequest input)
    {
        var html = await fileManagementClient.DownloadHtml(input.Content);
        var contentType = input.ContentType ?? ShopifyHtmlConverter.ExtractContentTypeFromHtml(html)
            ?? throw new PluginMisconfigurationException("Content type is missing. Provide it or include it in the file");
        var service = _factory.GetContentService(contentType) as IPrimaryLocaleContentService
            ?? throw new PluginMisconfigurationException($"Primary locale updates are unsupported for '{contentType}'");
        using var client = new Apps.Shopify.Api.ShopifyClient(Creds, apiVersion: PrimaryLocaleUpdateContext.ApiVersion);
        var context = new PrimaryLocaleUpdateContext(input, request => client.ExecuteWithErrorHandling<Newtonsoft.Json.Linq.JObject>(request));
        return await context.Run(html, TranslatableResources.Normalize(contentType), service);
    }

    [BlueprintActionDefinition(BlueprintAction.UploadContent)]
    [Action("Upload content", Description = "Upload content of a specific content type from a file")]
    public async Task UploadContent([ActionParameter] UploadContentRequest input)
    {
        string htmlContent = await fileManagementClient.DownloadHtml(input.Content);
        string contentType = 
            input.ContentType ?? 
            ShopifyHtmlConverter.ExtractContentTypeFromHtml(htmlContent) ??
            throw new PluginMisconfigurationException("Content type is missing. Provide it in the input or include it in the file");

        var service = _factory.GetContentService(contentType);
        var request = new UploadContentServiceRequest
        {
            HtmlContent = htmlContent,
            ContentId = input.ContentId,
            Locale = input.Locale,
            MarketId = input.MarketId
        };
        
        await service.Upload(request);
    }

    [BlueprintActionDefinition(BlueprintAction.DownloadContent)]
    [Action("Download content", Description = "Download content of a specific content type")]
    public async Task<DownloadContentResponse> DownloadContent(
        [ActionParameter] ContentTypeIdentifier contentType,
        [ActionParameter] DownloadContentRequest input)
    {
        var service = _factory.GetContentService(contentType.ContentType);
        var fileRecord = await service.Download(input);
        
        if (input.ExcludedKeys?.Any() is true)
            fileRecord = fileRecord with { Stream = ShopifyHtmlConverter.RemoveKeys(fileRecord.Stream, input.ExcludedKeys) };
        
        var file = await fileManagementClient.UploadFileRecord(fileRecord);
        return new(file);
    }

    [BlueprintActionDefinition(BlueprintAction.SearchContent)]
    [Action("Search content", Description = "Search through different content types with specific criteria")]
    public async Task<SearchContentResponse> SearchContent([ActionParameter] SearchContentRequest input)
    {
        input.Validate();
        input.ValidateMetafieldFilter();

        input.ContentTypes ??= TranslatableResources.SupportedContentTypes;

        if (input.IsSet())
        {
            input.ContentTypes = input.ContentTypes
                .Where(x => TranslatableResources.MetafieldFilterContentTypes
                    .Contains(TranslatableResources.Normalize(x), StringComparer.OrdinalIgnoreCase))
                .ToList();
        }

        var services = _factory.GetContentServices(input.ContentTypes);
        var response = await services.ExecuteMany(input);
        
        var words = input.NameExcludes?.Where(x => !string.IsNullOrWhiteSpace(x)).ToList();
        if (words is null || words.Count == 0)
            return response;

        return new(response.Items
            .Where(x => words.All(word => x.Name?.Contains(word, StringComparison.OrdinalIgnoreCase) != true))
            .ToList());
    }
    
    [Action("Search associated resources", Description = "Search all translatable resources associated with a given content ID or URL")]
    public async Task<SearchContentResponse> SearchAssociatedResources(
        [ActionParameter] ContentTypeIdentifier contentType,    // For the Content data handler in ContentOrUrlIdentifier
        [ActionParameter] ContentOrUrlIdentifier contentOrUrlIdentifier,
        [ActionParameter] SearchAssociatedResourcesRequest searchInput)
    {
        var contentId = await new ContentIdResolver(InvocationContext).Resolve(contentOrUrlIdentifier.ContentIdOrUrl);
        var items = await new RelatedContentCollector(InvocationContext).Collect(contentId);

        if (searchInput.ContentTypes?.Any() is not true) 
            return new(items);
        
        var contentTypes = searchInput.ContentTypes.Select(TranslatableResources.Normalize).ToHashSet();
        items = items.Where(x => contentTypes.Contains(x.ContentType)).ToList();

        return new(items);
    }
    
    [Action("Search content by text", 
        Description = "Search translatable content containing the given text. " +
                      "Theme content is searched in the selected theme or the live theme by default. " +
                      "Menus are matched by title only, not by menu item texts")]
    public async Task<SearchContentResponse> SearchContentByText([ActionParameter] SearchContentByTextRequest input)
    {
        var searcher = new ContentTextSearcher(InvocationContext);
        var items = await searcher.Search(input.SearchText, input.ContentTypes, input.ThemeId);
        return new(items);
    }
}
