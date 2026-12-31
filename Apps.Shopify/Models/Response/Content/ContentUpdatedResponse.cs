using Apps.Shopify.Models.Entities.Content;
using Blackbird.Applications.SDK.Blueprints.Interfaces.CMS;

namespace Apps.Shopify.Models.Response.Content;

public record ContentUpdatedResponse(List<ContentItemEntity> Items) 
    : IMultiDownloadableContentOutput<ContentItemEntity>
{
    public List<ContentItemEntity> Items { get; set; } = Items;
}