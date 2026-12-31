using Apps.Shopify.Models.Request.Content;
using Apps.Shopify.Models.Response.Content;
using Apps.Shopify.Services;
using Apps.Shopify.Services.Models;

namespace Apps.Shopify.Extensions;

public static class ContentServiceExtensions
{
    public static async Task<SearchContentResponse> ExecuteMany(
        this List<IContentService> contentServices,
        SearchContentRequest request)
    {
        var searchTasks = contentServices.Select(service => service.Search(request));
        var results = await Task.WhenAll(searchTasks);

        var allItems = results.SelectMany(x => x.Items).ToList();
        return new(allItems);
    }
    
    public static async Task<PollingResult> PollBySearch(this IContentService service, PollingContext context)
    {
        var result = await service.Search(new SearchContentRequest
        {
            NameContains = context.Input.NameContains,
            UpdatedAfter = context.After,
            UpdatedBefore = context.Before
        });

        return PollingResult.FromItems(result.Items);
    }
}
