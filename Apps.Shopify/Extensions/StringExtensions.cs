using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace Apps.Shopify.Extensions;

public static class StringExtensions
{
    private static readonly Regex UnsafeFileNameCharsRegex = new(@"[^\w.\-]", RegexOptions.Compiled);
    private static readonly Regex NonWordCharsRegex = new(@"[^\w]+", RegexOptions.Compiled);
    
    public static string GetShopifyItemId(this string adminApiId) => adminApiId.Split('/').Last();

    public static string GetFileName(this string contentFullId, string? marketFullId, string? name = null)
    {
        string slug = NonWordCharsRegex.Replace(name?.ToLowerInvariant() ?? string.Empty, "-").Trim('-');
        string fileName = slug.Length > 0
            ? slug
            : UnsafeFileNameCharsRegex.Replace(contentFullId.GetShopifyItemId(), "_");

        string market = string.Empty;
        if (!string.IsNullOrWhiteSpace(marketFullId))
            market = $"_market{marketFullId.GetShopifyItemId()}";

        return $"{fileName}{market}.html";
    }
    
    public static string ToLinkGid(this string menuItemGid) => $"gid://shopify/Link/{menuItemGid.Split('/')[^1]}";
    
    public static string ToSha256(this string value)
    {
        byte[] hashedData = SHA256.HashData(Encoding.UTF8.GetBytes(value));
        return Convert.ToHexString(hashedData);
    }
}