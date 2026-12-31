using Apps.Shopify.Constants;
using Apps.Shopify.Services.Base;
using Apps.Shopify.Services.Models;
using Blackbird.Applications.Sdk.Common.Invocation;

namespace Apps.Shopify.Services.Concrete;

public class StoreThemeSectionGroupService(InvocationContext invocationContext) 
    : BaseTranslatableResourceContentService(invocationContext), IPollingContentService
{
    protected override string ContentType => TranslatableResources.StoreThemeSectionGroup;
    
    public Task<PollingResult> PollUpdated(PollingContext context) => PollTranslatableResourceDigests(context);
}