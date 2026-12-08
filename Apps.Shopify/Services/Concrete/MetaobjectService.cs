using Apps.Shopify.Constants;
using Apps.Shopify.Constants.GraphQL;
using Apps.Shopify.Helper;
using Apps.Shopify.Models.Dto;
using Apps.Shopify.Models.Entities.Content;
using Apps.Shopify.Models.Entities.Metaobject;
using Apps.Shopify.Models.Request.Content;
using Apps.Shopify.Models.Response.Content;
using Apps.Shopify.Models.Response.Metaobject;
using Apps.Shopify.Services.Base;
using Apps.Shopify.Services.Models;
using Blackbird.Applications.Sdk.Common.Invocation;

namespace Apps.Shopify.Services.Concrete;

public partial class MetaobjectService(InvocationContext invocationContext) 
    : BaseContentService(invocationContext), IContentService, IPollingContentService
{
    protected override string ContentType => TranslatableResources.Metaobject;
    
    public async Task<ContentUpdatedResponse> PollUpdated(DateTime after, DateTime before, PollUpdatedContentRequest input)
    {
        var result = await Search(new SearchContentRequest
        {
            NameContains = input.NameContains,
            UpdatedAfter = after,
            UpdatedBefore = before
        });
        
        var items = result.Items
            .Select(x => new PollingContentItemEntity(x.ContentId, ContentType, x.Name, x.UpdatedAt!.Value))
            .ToList();
        
        return new(items);
    }
    
    public async Task<SearchContentResponse> Search(
        SearchContentRequest input,
        bool firstPageOnly = false,
        CancellationToken token = default)
    {
        var definitions = await Client.Paginate<MetaobjectDefinitionEntity, MetaobjectDefinitionsPaginationResponse>(
            GraphQlQueries.MetaobjectDefinitions,
            new Dictionary<string, object>(),
            firstPageOnly,
            token);

        // translatableResources has no dates. Therefore, we query metaobjects per definition so date filters work
        string? query = new QueryBuilder()
            .AddDateRange("updated_at", input.UpdatedAfter, input.UpdatedBefore)
            .AddDateRange("created_at", input.CreatedAfter, input.CreatedBefore)
            .Build();

        var items = new List<ContentItemEntity>();
        foreach (var definition in definitions.Where(x => x.IsTranslatable))
        {
            var metaobjects = await Client.Paginate<MetaobjectEntity, MetaobjectsPaginationResponse>(
                GraphQlQueries.MetaobjectsByType,
                QueryHelper.QueryToDictionary(query, new() { ["type"] = definition.Type }),
                firstPageOnly,
                token);

            items.AddRange(metaobjects
                .Where(x => MatchesName(x, definition, input.NameContains))
                .Select(x => new ContentItemEntity(x.Id, ContentType, $"{x.DisplayName} ({definition.Name})", x.UpdatedAt)));
        }

        return new(items);
    }
    
    public Task<FileRecord> Download(DownloadContentRequest input)
    {
        return DownloadTranslatableResource(input);
    }
    
    public Task Upload(UploadContentServiceRequest input)
    {
        return UploadTranslatableResource(input);
    }
    
    private static bool MatchesName(MetaobjectEntity metaobject, MetaobjectDefinitionEntity definition, string? nameContains)
    {
        return string.IsNullOrWhiteSpace(nameContains) ||
               metaobject.DisplayName.Contains(nameContains, StringComparison.OrdinalIgnoreCase) ||
               definition.Name.Contains(nameContains, StringComparison.OrdinalIgnoreCase);
    }
}