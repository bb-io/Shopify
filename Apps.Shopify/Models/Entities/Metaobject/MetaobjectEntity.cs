using Newtonsoft.Json;

namespace Apps.Shopify.Models.Entities.Metaobject;

public class MetaobjectEntity
{
    [JsonProperty("id")]
    public string Id { get; set; } = string.Empty;

    [JsonProperty("displayName")]
    public string DisplayName { get; set; } = string.Empty;

    [JsonProperty("updatedAt")]
    public DateTime UpdatedAt { get; set; }
}