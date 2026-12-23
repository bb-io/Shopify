using Apps.Shopify.DataSourceHandlers;
using Apps.Shopify.DataSourceHandlers.Static;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dictionaries;
using Blackbird.Applications.Sdk.Common.Dynamic;

namespace Apps.Shopify.Models.Request.Metafield;

public class MetafieldOwnerRequest
{
    [Display("Product ID", Description = "Product to update. For other content types use Content type and Content ID")]
    [DataSource(typeof(ProductDataHandler))]
    public string? ProductId { get; set; }

    [Display("Content type", Description = "Type of the content whose metafield should be updated. Use together with Content ID")]
    [StaticDataSource(typeof(MetafieldContentTypeDataHandler))]
    public string? ContentType { get; set; }

    [Display("Content ID", Description = "Content item whose metafield should be updated. Requires Content type")]
    [DataSource(typeof(MetafieldOwnerContentDataHandler))]
    public string? ContentId { get; set; }
}
