using Apps.Shopify.Constants;
using Apps.Shopify.Extensions;
using Apps.Shopify.Services.Base;
using Apps.Shopify.Services.Models;
using Blackbird.Applications.Sdk.Common.Invocation;

namespace Apps.Shopify.Services.Concrete;

public class StoreJsonTemplateService(InvocationContext invocationContext)
    : BaseThemeFileContentService(invocationContext), IPollingContentService
{
    protected override string ContentType => TranslatableResources.StoreThemeJsonTemplate;
    protected override string Folder => "templates/";
    protected override string GidType => "OnlineStoreThemeJsonTemplate";

    public Task<PollingResult> PollUpdated(PollingContext context) => this.PollBySearch(context);
}