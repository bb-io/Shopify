namespace Apps.Shopify.Models.Entities.Resource;

public class HandleEntity
{
    public string Id { get; set; } = string.Empty;
    public string Handle { get; set; } = string.Empty;
    public HandleEntity? Blog { get; set; } // Only for articles
}