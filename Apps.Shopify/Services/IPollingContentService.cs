using Apps.Shopify.Services.Models;

namespace Apps.Shopify.Services;

public interface IPollingContentService
{
    Task<PollingResult> PollUpdated(PollingContext context);
}
