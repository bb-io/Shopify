using Apps.Shopify.Helper;
using ShopifyTests.Base;

namespace Tests.Shopify.Unit;

[TestClass]
public class ContentIdResolverTests : TestBase
{
    [TestMethod]
    [DataRow("https://quickstart-1698791f.myshopify.com/products/this-is-my-test-product")]
    [DataRow("https://quickstart-1698791f.myshopify.com/collections/my-test-collection-123")]
    [DataRow("https://quickstart-1698791f.myshopify.com/collections/my-test-collection-123/products/test-product-blue-pants")]
    [DataRow("https://quickstart-1698791f.myshopify.com/pages/new-test-page")]
    [DataRow("https://quickstart-1698791f.myshopify.com/blogs/news")]
    [DataRow("https://quickstart-1698791f.myshopify.com/blogs/news/test-blog-post123")]
    [DataRow("gid://shopify/Product/8914482954524")]
    public async Task Resolve_ReturnsId(string contentIdOrUrl)
    {
        // Arrange
        var service = new ContentIdResolver(InvocationContext);

        // Act
        var id = await service.Resolve(contentIdOrUrl);

        // Assert
        Console.WriteLine(id);
        Assert.StartsWith("gid://shopify/", id);
    }
}