using Apps.Shopify.Models.Entities.Content;

namespace Apps.Shopify.Services.Models;

public record PollingResult(List<ContentItemEntity> Items, Dictionary<string, string> Digests)
{
    public static PollingResult FromItems(List<ContentItemEntity> items) => new(items, new());
}