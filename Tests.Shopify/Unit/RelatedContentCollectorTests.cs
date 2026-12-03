using Apps.Shopify.Helper;
using ShopifyTests.Base;

namespace Tests.Shopify.Unit;

[TestClass]
public class RelatedContentCollectorTests : TestBase
{
    [TestMethod]
    public async Task Collect_ReturnsRelatedContent()
    {
        // Arrange
        var collector = new RelatedContentCollector(InvocationContext);

        // Act
        var items = await collector.Collect("gid://shopify/Product/10745816351004");

        // Assert
        PrintJsonResult(items);
        Assert.IsNotEmpty(items);
    }
}