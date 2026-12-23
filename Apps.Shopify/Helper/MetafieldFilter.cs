using Apps.Shopify.Models.Entities.Product;
using Apps.Shopify.Models.Request.Content;
using Blackbird.Applications.Sdk.Common.Exceptions;

namespace Apps.Shopify.Helper;

public static class MetafieldFilter
{
    public static bool IsSet(this SearchContentRequest input)
    {
        return !string.IsNullOrEmpty(input.MetafieldKey) &&
               (!string.IsNullOrEmpty(input.MetafieldValueContains) ||
                !string.IsNullOrEmpty(input.MetafieldValueDoesNotContain));
    }

    public static void ValidateMetafieldFilter(this SearchContentRequest input)
    {
        var hasKey = !string.IsNullOrEmpty(input.MetafieldKey);
        var hasValueFilter = !string.IsNullOrEmpty(input.MetafieldValueContains) ||
                             !string.IsNullOrEmpty(input.MetafieldValueDoesNotContain);

        if (hasKey != hasValueFilter)
            throw new PluginMisconfigurationException(
                "Metafield key should be filled together with Metafield value contains and/or Metafield value does not contain");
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
            .Where(x =>
            {
                var value = metafieldSelector(x)?.Value;

                if (!string.IsNullOrEmpty(input.MetafieldValueContains) &&
                    value?.Contains(input.MetafieldValueContains, StringComparison.OrdinalIgnoreCase) != true)
                    return false;

                if (!string.IsNullOrEmpty(input.MetafieldValueDoesNotContain) &&
                    value?.Contains(input.MetafieldValueDoesNotContain, StringComparison.OrdinalIgnoreCase) == true)
                    return false;

                return true;
            })
            .ToList();
    }
}
