using Apps.Shopify.DataSourceHandlers;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dynamic;

namespace Apps.Shopify.Models.Identifiers;

public class ContentOrUrlIdentifier
{
    [Display("Content ID or URL"), DataSource(typeof(ContentDataHandler))]
    public string ContentIdOrUrl { get; set; } = string.Empty;
}