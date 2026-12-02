namespace Apps.Shopify.Models.Entities.Resource;

public class ReferenceFieldEntity
{
    public string? Id { get; set; } // Only metafields have ID, metaobject fields don't
    public string Type { get; set; } = string.Empty;
    public string? Value { get; set; }
}