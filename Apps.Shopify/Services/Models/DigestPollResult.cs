using Apps.Shopify.Models.Entities.Content;

namespace Apps.Shopify.Services.Models;

public record DigestPollResult(List<ContentItemEntity> Items, Dictionary<string, string> Digests);