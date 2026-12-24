using Apps.Shopify.DataSourceHandlers.Static;
using Apps.Shopify.Helper;
using Apps.Shopify.Models.Filters;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dictionaries;

namespace Apps.Shopify.Models.Request.Content;

public class SearchContentRequest : ICreatedDateFilter, IUpdatedDateFilter, IPublishedDateFilter
{
    [Display("Content types"), StaticDataSource(typeof(ContentTypeDataHandler))]
    public IEnumerable<string>? ContentTypes { get; set; }

    [Display("Name or title contains")]
    public string? NameContains { get; set; }

    [Display("Published after")]
    public DateTime? PublishedAfter { get; set; }

    [Display("Published before")]
    public DateTime? PublishedBefore { get; set; }

    [Display("Updated after")]
    public DateTime? UpdatedAfter { get; set; }

    [Display("Updated before")]
    public DateTime? UpdatedBefore { get; set; }

    [Display("Created after")]
    public DateTime? CreatedAfter { get; set; }

    [Display("Created before")]
    public DateTime? CreatedBefore { get; set; }

    [Display("Is published", 
        Description = "True - published only, false - unpublished only. Applies to products, collections, pages and articles")]
    public bool? IsPublished { get; set; }

    [Display("Exclude if name or title contains", Description = "Leaves out items whose name or title contains any of these words")]
    public IEnumerable<string>? NameExcludes { get; set; }

    [Display("Metafield key", Description = "Metafield key in the 'namespace.key' format, e.g. 'custom.translate'. " +
                                            "Applies to products, collections, pages, articles and blogs only; other content types are left out when set")]
    public string? MetafieldKey { get; set; }

    [Display("Metafield value contains", Description = "Returns only items whose metafield value contains this text. Requires Metafield key")]
    public string? MetafieldValueContains { get; set; }

    [Display("Metafield value does not contain", Description = "Leaves out items whose metafield value contains this text. Items without this metafield are kept. Requires Metafield key")]
    public string? MetafieldValueDoesNotContain { get; set; }

    public void Validate()
    {
        this.ValidateDates();
    }
}
