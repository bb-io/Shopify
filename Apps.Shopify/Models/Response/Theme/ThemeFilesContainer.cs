using Apps.Shopify.Models.Entities.Theme;
using Apps.Shopify.Models.Response.Pagination;

namespace Apps.Shopify.Models.Response.Theme;

public class ThemeFilesContainer
{
    public PaginationData<ThemeFileEntity> Files { get; set; } = new();
}