using Apps.Shopify.Models.Entities.Product;
using Apps.Shopify.Models.Request.Content;
using Blackbird.Applications.Sdk.Common.Exceptions;

namespace Apps.Shopify.Helper;

public static class MetafieldFilter
{
    public static bool IsSet(this SearchContentRequest input)
    {
        return !string.IsNullOrEmpty(input.MetafieldKey) && !string.IsNullOrEmpty(input.MetafieldValueContains);
    }

    public static void ValidateMetafieldFilter(this SearchContentRequest input)
    {
        if (string.IsNullOrEmpty(input.MetafieldKey) ^ string.IsNullOrEmpty(input.MetafieldValueContains))
            throw new PluginMisconfigurationException("Metafield key and Metafield value contains should be both either filled or empty");
    }

    public static Dictionary<string, object> ToVariables(this SearchContentRequest input)
    {
        var variables = new Dictionary<string, object>();
        if (!input.IsSet())
            return variables;

        variables["withMetafield"] = true;
        variables["metafieldKey"] = input.MetafieldKey!.Trim();
        return variables;
    }

    public static List<T> FilterByMetafield<T>(
        this List<T> items,
        SearchContentRequest input,
        Func<T, ProductMetafield?> metafieldSelector)
    {
        if (!input.IsSet())
            return items;

        return items
            .Where(x => metafieldSelector(x)?.Value?
                .Contains(input.MetafieldValueContains!, StringComparison.OrdinalIgnoreCase) == true)
            .ToList();
    }
}
