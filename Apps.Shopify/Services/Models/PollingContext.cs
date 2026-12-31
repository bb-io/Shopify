using Apps.Shopify.Models.Request.Content;

namespace Apps.Shopify.Services.Models;

public record PollingContext(
    DateTime After,
    DateTime Before,
    IReadOnlyDictionary<string, string> KnownDigests,
    PollUpdatedContentRequest Input);