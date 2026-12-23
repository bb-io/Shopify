using Apps.Shopify.Invocables;
using Apps.Shopify.Models.Request.Content;
using Apps.Shopify.Models.Request.Metafield;
using Apps.Shopify.Services;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dynamic;
using Blackbird.Applications.Sdk.Common.Exceptions;
using Blackbird.Applications.Sdk.Common.Invocation;

namespace Apps.Shopify.DataSourceHandlers;

public class MetafieldOwnerContentDataHandler : ShopifyInvocable, IAsyncDataSourceItemHandler
{
    private readonly string _contentType;

    public MetafieldOwnerContentDataHandler(InvocationContext invocationContext, [ActionParameter] MetafieldOwnerRequest owner)
        : base(invocationContext)
    {
        if (string.IsNullOrEmpty(owner.ContentType))
            throw new PluginMisconfigurationException("Please specify content type first.");

        _contentType = owner.ContentType;
    }

    public async Task<IEnumerable<DataSourceItem>> GetDataAsync(DataSourceContext context, CancellationToken cancellationToken)
    {
        var service = new ContentServiceFactory(InvocationContext).GetContentService(_contentType);

        var searchRequest = new SearchContentRequest { NameContains = context.SearchString };
        var searchResult = await service.Search(searchRequest, firstPageOnly: true, cancellationToken);

        return searchResult.Items.Select(x => new DataSourceItem(x.ContentId, x.Name)).ToList();
    }
}
