using ShopifyTests.Base;
using Apps.Shopify.Actions;
using Apps.Shopify.Constants;
using Apps.Shopify.Models.Identifiers;
using Apps.Shopify.Models.Request.Content;
using Blackbird.Applications.Sdk.Common.Exceptions;

namespace Tests.Shopify;

[TestClass]
public class ContentTests : TestBase
{
    [TestMethod]
    public async Task SearchContent_ReturnsContent()
    {
		// Arrange
		var action = new ContentActions(InvocationContext, FileManager);
		var input = new SearchContentRequest
		{
			ContentTypes = [TranslatableResources.StoreThemeJsonTemplate],
			UpdatedAfter = new DateTime(2026, 01, 01)
        };

		// Act
		var result = await action.SearchContent(input);

		// Assert
		PrintJsonResult(result);
		Assert.IsNotNull(result);
	}

	[TestMethod]
	public async Task SearchContent_WithMetafieldFilter_ReturnsOnlyMatchingItems()
	{
		// Arrange
		var action = new ContentActions(InvocationContext, FileManager);
		var input = new SearchContentRequest
		{
			ContentTypes = [TranslatableResources.Product, TranslatableResources.Collection, TranslatableResources.Page,
				TranslatableResources.Article, TranslatableResources.Blog],
			MetafieldKey = "custom.translate",
			MetafieldValueContains = "true"
		};

		// Act
		var result = await action.SearchContent(input);

		// Assert
		PrintJsonResult(result);
		Assert.IsNotNull(result);
	}

	[TestMethod]
	public async Task SearchContent_WithMetafieldFilterAndNoContentTypes_SkipsTypesWithoutMetafields()
	{
		// Arrange
		var action = new ContentActions(InvocationContext, FileManager);
		var input = new SearchContentRequest
		{
			MetafieldKey = "custom.translate",
			MetafieldValueContains = "true"
		};

		// Act
		var result = await action.SearchContent(input);

		// Assert
		PrintJsonResult(result);
		Assert.IsFalse(result.Items.Any(x => x.ContentType == TranslatableResources.Theme));
	}

	[TestMethod]
	public async Task SearchContent_WithMetafieldDoesNotContain_ReturnsNonMatchingItems()
	{
		// Arrange
		var action = new ContentActions(InvocationContext, FileManager);
		var input = new SearchContentRequest
		{
			ContentTypes = [TranslatableResources.Product, TranslatableResources.Collection, TranslatableResources.Page,
				TranslatableResources.Article, TranslatableResources.Blog],
			MetafieldKey = "custom.translate",
			MetafieldValueDoesNotContain = "true"
		};

		// Act
		var result = await action.SearchContent(input);

		// Assert
		PrintJsonResult(result);
		Assert.IsNotNull(result);
	}

	[TestMethod]
	public async Task SearchContent_WithMetafieldDoesNotContainWithoutKey_ThrowsMisconfiguration()
	{
		// Arrange
		var action = new ContentActions(InvocationContext, FileManager);
		var input = new SearchContentRequest { MetafieldValueDoesNotContain = "true" };

		// Act & Assert
		await Assert.ThrowsExactlyAsync<PluginMisconfigurationException>(() => action.SearchContent(input));
	}

	[TestMethod]
	public async Task SearchContent_WithMetafieldKeyOnly_ThrowsMisconfiguration()
	{
		// Arrange
		var action = new ContentActions(InvocationContext, FileManager);
		var input = new SearchContentRequest { MetafieldKey = "custom.translate" };

		// Act & Assert
		await Assert.ThrowsExactlyAsync<PluginMisconfigurationException>(() => action.SearchContent(input));
	}

	[TestMethod]
	public async Task DownloadContent_IsSuccess()
	{
        // Arrange
        var action = new ContentActions(InvocationContext, FileManager);
		var contentType = new ContentTypeIdentifier
		{
			ContentType = TranslatableResources.Article
		};
		var input = new DownloadContentRequest
		{
			ContentId = "gid://shopify/Metaobject/309153005852",
			Locale = "en",
			ExcludedKeys = ["icon"]
			//MarketId = "gid://shopify/Market/94465523996"
        };

		// Act
		var result = await action.DownloadContent(contentType, input);

        // Assert
        Console.WriteLine(result.Content.Name);
        Assert.IsNotNull(result);
    }

	[TestMethod]
	public async Task UploadContent_IsSuccess()
	{
        // Arrange
        var action = new ContentActions(InvocationContext, FileManager);
		var input = new UploadContentRequest
		{
			Content = new FileReference { Name = "test.html" },
			Locale = "uk",
			//MarketId = "gid://shopify/Market/94465523996"
		};

        // Act
		await action.UploadContent(input);
    }

	[TestMethod]
	public async Task SearchAssociatedResources_ReturnsRelatedContent()
	{
		// Arrange
		var action = new ContentActions(InvocationContext, FileManager);
		var contentType = new ContentTypeIdentifier { };
		var contentUrlOrId = new ContentOrUrlIdentifier { ContentIdOrUrl = "https://quickstart-1698791f.myshopify.com/collections/my-test-collection-123/products/test-product-blue-pants" };
		var searchInput = new SearchAssociatedResourcesRequest { };

		// Act
		var result = await action.SearchAssociatedResources(contentType, contentUrlOrId, searchInput);

		// Assert
		PrintJsonResult(result.Items);
		Assert.IsNotEmpty(result.Items);
	}
}
