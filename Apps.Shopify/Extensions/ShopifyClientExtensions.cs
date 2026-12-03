using Apps.Shopify.Api;
using Apps.Shopify.Constants.GraphQL;
using Apps.Shopify.Models.Entities.Theme;
using Apps.Shopify.Models.Response.Theme;

namespace Apps.Shopify.Extensions;

public static class ShopifyClientExtensions
{
    public static async Task<string?> GetLiveThemeId(this ShopifyClient client)
    {
        var themes = await client.PaginateOnce<ThemeEntity, ThemesPaginationResponse>(
            GraphQlQueries.Themes,
            new() { ["roles"] = new[] { "MAIN" } });

        return themes.FirstOrDefault()?.Id;
    }
}