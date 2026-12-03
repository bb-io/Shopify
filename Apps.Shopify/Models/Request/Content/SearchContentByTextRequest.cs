using Apps.Shopify.DataSourceHandlers;
using Apps.Shopify.DataSourceHandlers.Static;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dictionaries;
using Blackbird.Applications.Sdk.Common.Dynamic;

namespace Apps.Shopify.Models.Request.Content;

public class SearchContentByTextRequest
{
    [Display("Search text")]
    public string SearchText { get; set; } = string.Empty;

    [Display("Content types", Description = "All except Metafield by default (metafields search can be very slow)")] 
    [StaticDataSource(typeof(ContentTypeDataHandler))]
    public List<string>? ContentTypes { get; set; }

    [Display("Theme ID", Description = "Theme content is searched in this theme. The live theme is used by default")]
    [DataSource(typeof(ThemeDataHandler))]
    public string? ThemeId { get; set; }
}