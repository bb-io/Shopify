using Apps.Shopify.DataSourceHandlers;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dynamic;
using Blackbird.Applications.SDK.Blueprints.Interfaces.CMS;

namespace Apps.Shopify.Models.Request.Content;

public class DownloadContentRequest : IDownloadContentInput
{
    [Display("Content ID"), DataSource(typeof(ContentDataHandler))]
    public string ContentId { get; set; } = string.Empty;

    [Display("Locale"), DataSource(typeof(LanguageDataHandler))]
    public string Locale { get; set; } = string.Empty;

    [Display("Market ID"), DataSource(typeof(MarketDataHandler))]
    public string? MarketId { get; set; }

    [Display("Outdated", Description = "False by default")]
    public bool? Outdated { get; set; }

    [Display("Include blog posts for downloaded blog", Description = "False by default")]
    public bool? IncludeBlogPosts { get; set; }

    [Display("Include all product metafields")]
    public bool? IncludeMetafields { get; set; }
    
    [Display("Product metafield keys", Description = "Download only these metafields")]
    [DataSource(typeof(ProductMetafieldKeyDataHandler))]
    public IEnumerable<string>? MetafieldKeys { get; set; }

    [Display("Include product options")]
    public bool? IncludeOptions { get; set; }

    [Display("Include product option values")]
    public bool? IncludeOptionValues { get; set; }

    [Display("Asset keys", Description = "Specific store assets to translate"), DataSource(typeof(AssetThemeDataHandler))]
    public IEnumerable<string>? AssetKeys { get; set; }
    
    [Display("Product metafield name contains", Description = "Download only product metafields whose name contains this text")]
    public string? MetafieldNameContains { get; set; }

    [Display("Exclude field keys", Description = "Fields with these keys are left out of the file")]
    public IEnumerable<string>? ExcludedKeys { get; set; }
}
