using Apps.Shopify.Constants;
using ShopifyTests.Base;
using Apps.Shopify.Polling;
using Apps.Shopify.Polling.Models.Memory;
using Apps.Shopify.Models.Request.Content;
using Blackbird.Applications.Sdk.Common.Polling;

namespace Tests.Shopify;

[TestClass]
public class ContentPollingTests : TestBase
{
    [TestMethod]
    public async Task OnContentUpdated_ReturnsUpdatedContent()
    {
		// Arrange
		var polling = new ContentPollingList(InvocationContext);
		var digests = new Dictionary<string, string>
		{
		};
		var memory = new DigestDateMemory
		{
			LastInteractionDate = DateTime.UtcNow - TimeSpan.FromMinutes(5),
			Digests = digests
		};
        var request = new PollingEventRequest<DigestDateMemory> { Memory = memory };
        var input = new PollUpdatedContentRequest { ContentTypes = [TranslatableResources.Metaobject] };

        // Act
        var result = await polling.OnContentUpdated(request, input);

        // Assert
        PrintJsonResult(result);
        Assert.IsNotNull(result);
    }
}
