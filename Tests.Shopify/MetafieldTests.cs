using ShopifyTests.Base;
using Apps.Shopify.Actions;
using Apps.Shopify.Constants;
using Blackbird.Applications.Sdk.Common.Exceptions;
using Apps.Shopify.Models.Request.Metafield;
using Apps.Shopify.Models.Identifiers;
using Apps.Shopify.Models.Identifiers.Optional;

namespace Tests.Shopify;

[TestClass]
public class MetafieldTests : TestBase
{
    [TestMethod]
    public async Task UpdateMetafiled_IsSuccess()
    {
        var actions = new MetafieldActions(InvocationContext, FileManager);
        var metafiledRequest = new MetafieldDefinitionIdentifier { MetafieldDefinitionId= "gid://shopify/MetafieldDefinition/178835980618" };
        var productRequest = new MetafieldOwnerRequest { ContentType = TranslatableResources.Product, ContentId = "gid://shopify/Product/15098755907968" };
        string value = "false";

        await actions.UpdateMetafield(productRequest, metafiledRequest, value);
    }

    [TestMethod]
    public async Task UpdateMetafield_ForCollection_IsSuccess()
    {
        var actions = new MetafieldActions(InvocationContext, FileManager);
        // Collection "Home page" and its "translate" metafield definition in the Shopify_Dev test store
        var metafieldRequest = new MetafieldDefinitionIdentifier { MetafieldDefinitionId = "gid://shopify/MetafieldDefinition/408557420828" };
        var owner = new MetafieldOwnerRequest
        {
            ContentType = TranslatableResources.Collection,
            ContentId = "gid://shopify/Collection/465108861212"
        };

        await actions.UpdateMetafield(owner, metafieldRequest, "true");
    }

    [TestMethod]
    public async Task UpdateMetafield_WithoutOwner_ThrowsMisconfiguration()
    {
        var actions = new MetafieldActions(InvocationContext, FileManager);
        var metafieldRequest = new MetafieldDefinitionIdentifier { MetafieldDefinitionId = "gid://shopify/MetafieldDefinition/0" };

        await Assert.ThrowsExactlyAsync<PluginMisconfigurationException>(
            () => actions.UpdateMetafield(new MetafieldOwnerRequest(), metafieldRequest, "true"));
    }

    [TestMethod]
    public async Task SearchMetafields_ReturnsMetafields()
    {
        // Arrange
        var action = new MetafieldActions(InvocationContext, FileManager);
        var input = new SearchMetafieldsRequest
        {
            OwnerType = "PRODUCT",
            NameContains = "mount",
        };

        // Act
        var result = await action.SearchMetafields(input);

        // Assert
        PrintJsonResult(result);
        Assert.IsNotNull(result);
    }

    [TestMethod]
    public async Task GetMetafieldContent_IsSuccess()
    {
        // Arrange
        var action = new MetafieldActions(InvocationContext, FileManager);
        var product = new ProductIdentifier { ProductId = "gid://shopify/Product/10745816351004" };
        var locale = new LocaleIdentifier { Locale = "en" };
        var outdated = new OutdatedOptionalIdentifier { Outdated = false };
        var marketId = new OptionalMarketIdentifier { };

        // Act
        var result = await action.GetMetafieldContent(product, locale, outdated, marketId);

        // Assert
        Console.WriteLine(result.File.Name);
        Assert.IsNotNull(result);
    }

    [TestMethod]
    public async Task UpdateMetaFieldContent_IsSuccess()
    {
        // Arrange
        var action = new MetafieldActions(InvocationContext, FileManager);
        var input = new UploadMetafieldRequest
        {
            File = new FileReference { Name = "test.html" },
        };
        var locale = new NonPrimaryLocaleIdentifier { Locale = "nl" };
        var marketId = new OptionalMarketIdentifier { };

        // Act
        await action.UpdateMetaFieldContent(input, locale, marketId);
    }

    [TestMethod]
    public async Task GetMetafield_ReturnsMetafield()
    {
        // Arrange
        var action = new MetafieldActions(InvocationContext, FileManager);
        var product = new ProductIdentifier { ProductId = "gid://shopify/Product/10745816351004" };
        var metafieldKey = new MetafieldKeyIdentifier { MetafieldKey = "test_data.binding_mount" };

        // Act
        var result = await action.GetMetafield(metafieldKey, product);

        // Assert
        PrintJsonResult(result);
        Assert.IsNotNull(result);
    }
}
