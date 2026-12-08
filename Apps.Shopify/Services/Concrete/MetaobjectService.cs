using Apps.Shopify.Constants;
using Apps.Shopify.Constants.GraphQL;
using Apps.Shopify.Helper;
using Apps.Shopify.Models.Entities.Content;
using Apps.Shopify.Models.Entities.Metaobject;
using Apps.Shopify.Models.Request.Content;
using Apps.Shopify.Models.Response.Content;
using Apps.Shopify.Models.Response.Metaobject;
using Apps.Shopify.Services.Base;
using Blackbird.Applications.Sdk.Common.Invocation;

namespace Apps.Shopify.Services.Concrete;

public partial class MetaobjectService(InvocationContext invocationContext) : BaseTranslatableResourceContentService(invocationContext)
{
    protected override string ContentType => TranslatableResources.Metaobject;
    
    public override async Task<SearchContentResponse> Search(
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
    
    private static bool MatchesName(MetaobjectEntity metaobject, MetaobjectDefinitionEntity definition, string? nameContains)
    {
        return string.IsNullOrWhiteSpace(nameContains) ||
               metaobject.DisplayName.Contains(nameContains, StringComparison.OrdinalIgnoreCase) ||
               definition.Name.Contains(nameContains, StringComparison.OrdinalIgnoreCase);
    }
}