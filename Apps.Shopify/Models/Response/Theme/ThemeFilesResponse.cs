using Apps.Shopify.Models.Entities.Theme;
using Apps.Shopify.Models.Response.Pagination;
using Newtonsoft.Json;

namespace Apps.Shopify.Models.Response.Theme;

public class ThemeFilesResponse : IPaginationResponse<ThemeFileEntity>
{
    public ThemeFilesContainer Theme { get; set; } = new();

    [JsonIgnore]
    public PaginationData<ThemeFileEntity> Items
    {
        get => Theme.Files;
        set => Theme.Files = value;
    }
}