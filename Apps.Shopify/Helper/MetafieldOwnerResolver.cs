using Apps.Shopify.Constants;
using Apps.Shopify.Models.Request.Metafield;
using Blackbird.Applications.Sdk.Common.Exceptions;

namespace Apps.Shopify.Helper;

public static class MetafieldOwnerResolver
{
    public static string GetOwnerType(string? contentType)
    {
        if (string.IsNullOrEmpty(contentType))
            return "PRODUCT";

        return TranslatableResources.Normalize(contentType) switch
        {
            TranslatableResources.Product => "PRODUCT",
            TranslatableResources.Collection => "COLLECTION",
            TranslatableResources.Page => "PAGE",
            TranslatableResources.Article => "ARTICLE",
            TranslatableResources.Blog => "BLOG",
            _ => throw new PluginMisconfigurationException(
                $"Metafields are not supported for the '{contentType}' content type. " +
                $"Supported types: {string.Join(", ", TranslatableResources.MetafieldFilterContentTypes)}")
        };
    }

    public static string ResolveOwnerId(this MetafieldOwnerRequest owner)
    {
        var hasProduct = !string.IsNullOrEmpty(owner.ProductId);
        var hasContent = !string.IsNullOrEmpty(owner.ContentId);

        if (hasProduct && hasContent)
            throw new PluginMisconfigurationException(
                "Please specify either Product ID or Content type with Content ID, not both");

        if (hasProduct)
            return owner.ProductId!;

        if (!hasContent)
            throw new PluginMisconfigurationException(
                "Please specify Product ID, or Content type with Content ID");

        if (string.IsNullOrEmpty(owner.ContentType))
            throw new PluginMisconfigurationException("Please specify Content type for the provided Content ID");

        // Validates that the content type supports metafields
        GetOwnerType(owner.ContentType);
        return owner.ContentId!;
    }
}
