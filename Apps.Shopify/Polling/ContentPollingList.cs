using Apps.Shopify.Constants;
using Apps.Shopify.Invocables;
using Apps.Shopify.Models.Entities.Content;
using Apps.Shopify.Models.Request.Content;
using Apps.Shopify.Polling.Models.Memory;
using Apps.Shopify.Services;
using Apps.Shopify.Services.Models;
using Blackbird.Applications.Sdk.Common.Invocation;
using Blackbird.Applications.Sdk.Common.Polling;
using Blackbird.Applications.SDK.Blueprints;
using Blackbird.Applications.Sdk.Common;

namespace Apps.Shopify.Polling;

[PollingEventList("Content")]
public class ContentPollingList(InvocationContext invocationContext) : ShopifyInvocable(invocationContext)
{
    private readonly ContentServiceFactory _factory = new(invocationContext);

    [BlueprintEventDefinition(BlueprintEvent.ContentCreatedOrUpdated)]
    [MultipleEvents, PollingEvent("On content updated", "Triggered when a content item is created or updated")]
    public async Task<PollingEventResponse<DigestDateMemory, List<ContentItemEntity>>> OnContentUpdated(
        PollingEventRequest<DigestDateMemory> request,
        [PollingEventParameter] PollUpdatedContentRequest input)
    {
        var now = DateTime.UtcNow;
        bool isFirstPoll = request.Memory?.LastInteractionDate is null;
        
        var context = new PollingContext(
            request.Memory?.LastInteractionDate ?? now,
            now,
            request.Memory?.Digests ?? new Dictionary<string, string>(),
            input);
        
        var contentTypes = input.ContentTypes ?? TranslatableResources.SupportedPollingContentTypes;
        var items = new List<ContentItemEntity>();
        var digests = new Dictionary<string, string>();
        
        foreach (var service in _factory.GetPollingContentServices(contentTypes))
        {
            var result = await service.PollUpdated(context);
            items.AddRange(result.Items);

            // Only digests of content that still exists are kept, so deleted content drops out of memory
            foreach (var (id, digest) in result.Digests)
                digests[id] = digest;
        }

        bool flyBird = !isFirstPoll && items.Count > 0;
        return new()
        {
            FlyBird = flyBird,
            Result = flyBird ? items : null,
            Memory = new() { LastInteractionDate = now, Digests = digests }
        };
    }
}
