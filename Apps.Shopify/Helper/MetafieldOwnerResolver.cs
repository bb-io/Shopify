using Apps.Shopify.Constants;
using Apps.Shopify.Models.Request.Metafield;
using Blackbird.Applications.Sdk.Common.Exceptions;

namespace Apps.Shopify.Helper;

public static class MetafieldOwnerResolver
{
    public static string GetOwnerType(string? contentType)
    {
        if (string.IsNullOrEmpty(contentType))
            throw new PluginMisconfigurationException("Please specify content type first.");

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
        // Validates that the content type is set and supports metafields
        GetOwnerType(owner.ContentType);

        if (string.IsNullOrEmpty(owner.ContentId))
            throw new PluginMisconfigurationException("Please specify the content ID");

        return owner.ContentId;
    }
}
