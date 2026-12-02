using Apps.Shopify.Models.Response.Pagination;

namespace Apps.Shopify.Models.Entities.Resource;

public class RelatedNodeEntity
{
    public string Id { get; set; } = string.Empty;
    public string? TemplateSuffix { get; set; }
    public PaginationData<ReferenceFieldEntity>? Metafields { get; set; }
    public List<ReferenceFieldEntity>? Fields { get; set; }
    public PaginationData<MediaEntity>? Media { get; set; }
}