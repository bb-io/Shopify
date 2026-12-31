using Apps.Shopify.Constants;
using Apps.Shopify.Extensions;
using Apps.Shopify.Services.Base;
using Apps.Shopify.Services.Models;
using Blackbird.Applications.Sdk.Common.Invocation;

namespace Apps.Shopify.Services.Concrete;

public class StoreThemeSectionGroupService(InvocationContext invocationContext)
    : BaseThemeFileContentService(invocationContext), IPollingContentService
{
    protected override string ContentType => TranslatableResources.StoreThemeSectionGroup;
    protected override string Folder => "sections/";
    protected override string GidType => "OnlineStoreThemeSectionGroup";
    
    public Task<PollingResult> PollUpdated(PollingContext context) => this.PollBySearch(context);
}