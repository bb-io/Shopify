using Apps.Shopify.Constants;
using Apps.Shopify.Helper;
using ShopifyTests.Base;

namespace Tests.Shopify.Unit;

[TestClass]
public class ContentTextSearcherTests : TestBase
{
    [TestMethod]
    [DataRow("test product", TranslatableResources.Product)]
    [DataRow("OpenAI please translate", TranslatableResources.Product)] // In the <p> tag
    [DataRow("Add to cart", TranslatableResources.Theme)]
    [DataRow("Add to cart", TranslatableResources.StoreThemeLocaleContent)]
    public async Task SearchContentByText_ReturnsMatches(string text, string contentType)
    {
        // Arrange
        var searcher = new ContentTextSearcher(InvocationContext);

        // Act
        var items = await searcher.Search(text, [contentType], null);

        // Assert
        PrintJsonResult(items);
        Assert.IsNotEmpty(items);
    }
}