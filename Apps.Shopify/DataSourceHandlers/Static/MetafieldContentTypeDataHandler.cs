using Apps.Shopify.Constants;
using Blackbird.Applications.Sdk.Common.Dictionaries;
using Blackbird.Applications.Sdk.Common.Dynamic;

namespace Apps.Shopify.DataSourceHandlers.Static;

public class MetafieldContentTypeDataHandler : IStaticDataSourceItemHandler
{
    public IEnumerable<DataSourceItem> GetData()
    {
        return TranslatableResources.MetafieldFilterContentTypes.Select(x => new DataSourceItem(x, x));
    }
}
