namespace Apps.Shopify.Constants.GraphQL;

public static class GraphQlQueries
{
    public const string Markets =
      """
      query ($limit: Int!, $after: String, $query: String) {
        markets (first: $limit, after: $after, query: $query) {
          nodes {
            id
            name
          }
          pageInfo {
            endCursor
            hasNextPage
            startCursor
          }
        }
      }
      """;
  
    public const string Locales =
        @"query {
          shopLocales {
            locale
            name
            primary
            published
          }
        }";

    public const string Products =
        @"query ($limit: Int!, $after: String, $query: String, $withMetafield: Boolean = false, $metafieldKey: String = """") {
            products (first: $limit, after: $after, query: $query){
              nodes {
                 id
                 title
                 handle
                 createdAt
                 publishedAt
                 updatedAt
                 description
                 onlineStoreUrl
                 productType
                 status
                 metafield(key: $metafieldKey) @include(if: $withMetafield) { value }
               }
              pageInfo {
                 endCursor
                 hasNextPage
                 startCursor
              }
            }
          }";

    public const string ProductsWithMetafields =
        @"query ($limit: Int!, $after: String, $query: String, $metafieldKey: String!) {
            products (first: $limit, after: $after, query: $query){
              nodes {
                 id
                 title
                 handle
                 createdAt
                 publishedAt
                 description
                 onlineStoreUrl
                 productType
                 status
                 metafield(key: $metafieldKey) {
                    value
                 }
               }
              pageInfo {
                 endCursor
                 hasNextPage
                 startCursor
              }
            }
          }";

    public const string TranslatableResources =
      """
      query ($resourceType: TranslatableResourceType!, $after: String, $limit: Int!) {
        translatableResources(first: $limit, after: $after, resourceType: $resourceType) {
          nodes {
            resourceId
            translatableContent {
              key
              value
              digest
            }
          }
          pageInfo {
            endCursor
            hasNextPage
            startCursor
          }
        }
      }
      """;

    public const string TranslatableResourcesWithTranslations =
        @"query ($outdated: Boolean, $resourceType: TranslatableResourceType!, $after: String, $limit: Int!, $locale: String!, $marketId: ID) {
          translatableResources(first: $limit, after: $after, resourceType: $resourceType) {
              nodes {
                 resourceId
                 translations(locale: $locale, outdated: $outdated, marketId: $marketId) {
                    key
                    value
                 }
                 translatableContent {
                    key
                    value
                    digest
                 }
               }
              pageInfo {
                 endCursor
                 hasNextPage
                 startCursor
              }
          }
        }";

    public const string TranslatableResourcesByIds =
      """
      query ($outdated: Boolean, $resourceIds: [ID!]!, $after: String, $limit: Int!, $locale: String!, $marketId: ID) {
        translatableResourcesByIds(first: $limit, after: $after, resourceIds: $resourceIds) {
          nodes {
            resourceId
            translations(locale: $locale, outdated: $outdated, marketId: $marketId) {
              key
              value
           }
           translatableContent {
              key
              value
              digest
           }
          }
          pageInfo {
             endCursor
             hasNextPage
             startCursor
          }
        }
      }
      """;

    public const string TranslatableResourceContent =
      """
      query ($resourceId: ID!) {
        translatableResource(resourceId: $resourceId) {
          translatableContent {
            key
            value
            digest
            locale
            type
          }
        }
      }
      """;

    public const string TranslatableResourceTranslations =
        @"query ($outdated: Boolean, $resourceId: ID!, $locale: String!, $marketId: ID) {
          translatableResource(resourceId: $resourceId) {
               translations(locale: $locale, outdated: $outdated, marketId: $marketId) {
                  key
                  value
                }
                translatableContent {
                  key
                  value
                  digest
                  locale
                  type
                }
          }
        }";

    public const string Events =
        @"query ($after: String, $limit: Int!) {
          webhookSubscriptions(first: $limit, after: $after) {
              nodes {
                 id
                 topic
                 callbackUrl
               }
              pageInfo {
                 endCursor
                 hasNextPage
                 startCursor
              }
          }
        }";

    public const string ProductMetaFields =
      """
      query ($resourceId: ID!, $after: String, $limit: Int!) {
        product(id: $resourceId) {
          metafields(first: $limit, after: $after) {
            nodes {
              id
              namespace
              key
              value
              compareDigest
              definition {
                name
              }
            }
            pageInfo {
              endCursor
              hasNextPage
              startCursor
            }
          }
        }
      }
      """;

    public const string Product =
      """
      query ($resourceId: ID!, $locale: String!, $marketId: ID) {
        product(id: $resourceId) {
          id
          title
          handle
          options {
            id            
            name            
            optionValues {
              id
              name
              translations(locale: $locale, marketId: $marketId) {
                key
                value
              }  
            }            
            translations(locale: $locale, marketId: $marketId) {
              key
              value
            }            
          }
          translations(locale: $locale, marketId: $marketId) {
            key
            value
          }  
        }
      }
      """;

    public const string MetafieldDefinitions =
        @"query ($limit: Int!, $after: String, $ownerType: MetafieldOwnerType!, $query: String) {
            metafieldDefinitions (first: $limit, after: $after, ownerType: $ownerType, query: $query) {
              nodes {
                 id
                 key
                 name
                 namespace
                 type {
                   name
                 }
               }
              pageInfo {
                 endCursor
                 hasNextPage
                 startCursor
              }
            }
          }";

    public const string MetafieldDefinition =
        @"query ($id: ID!) {
          metafieldDefinition(id: $id) {
            id
            name
            key
            namespace
            type{
              name
            }
          }
        }";

    public const string Collections =
        @"query ($limit: Int!, $after: String, $query: String, $withMetafield: Boolean = false, $metafieldKey: String = """") {
          collections(first: $limit, after: $after, query: $query) {
            nodes {
              id
              title
              description
              updatedAt
              metafield(key: $metafieldKey) @include(if: $withMetafield) { value }
            }
            pageInfo {
              endCursor
              hasNextPage
              startCursor
            }
          }
        }";

    public const string Articles =
        @"query ($limit: Int!, $after: String, $query: String, $withMetafield: Boolean = false, $metafieldKey: String = """") {
          articles(first: $limit, after: $after, query: $query) {
            nodes {
              id
              title
              publishedAt
              createdAt
              updatedAt
              blog {
                id
              }
              author {
                name
              }
              handle
              metafield(key: $metafieldKey) @include(if: $withMetafield) { value }
            }
            pageInfo {
              endCursor
              hasNextPage
              startCursor
            }
          }
        }";

    public const string Blogs =
        @"query ($limit: Int!, $after: String, $query: String, $withMetafield: Boolean = false, $metafieldKey: String = """") {
          blogs(first: $limit, after: $after, query: $query) {
            nodes {
              id
              title
              createdAt
              updatedAt
              metafield(key: $metafieldKey) @include(if: $withMetafield) { value }
            }
            pageInfo {
              endCursor
              hasNextPage
              startCursor
            }
          }
        }";

    public const string Pages =
        @"query ($limit: Int!, $after: String, $query: String, $withMetafield: Boolean = false, $metafieldKey: String = """") {
          pages(first: $limit, after: $after, query: $query) {
            nodes {
              id
              title
              createdAt
              updatedAt
              publishedAt
              handle
              metafield(key: $metafieldKey) @include(if: $withMetafield) { value }
            }
            pageInfo {
              endCursor
              hasNextPage
              startCursor
            }
          }
        }";

    public const string Themes =
        @"query ($limit: Int!, $after: String,  $roles: [ThemeRole!]) {
          themes(first: $limit, after: $after, roles: $roles) {
            nodes {
              id
              name
              role
              createdAt
              updatedAt
            }
            pageInfo {
              hasNextPage
              endCursor
              startCursor
            }
          }
        }";

    public const string TranslatableResourceIds =
        @"query ($resourceId: ID!) {
          translatableResource(resourceId: $resourceId) {
            resourceId
            translatableContent {
              key
            }
          }
        }";

    public const string Menus =
      """
      query ($limit: Int!, $after: String, $query: String) {
        menus(first: $limit, after: $after, query: $query) {
          nodes {
            id
            title
            handle
          }
          pageInfo {
            endCursor
            hasNextPage
            startCursor
          }
        }
      }
      """;

    public const string Menu =
      """
      query ($resourceId: ID!) {
        menu(id: $resourceId) {
          id
          title
          handle
          items {
            id
            title
            items {
              id
              title
              items { id title }
            }
          }
        }
      }
      """;
    
    public const string MenusWithItems =
      """
      query ($limit: Int!, $after: String, $query: String) {
        menus(first: $limit, after: $after, query: $query) {
          nodes {
            id
            title
            items { 
              id 
              items { 
                id 
                items { 
                  id 
                } 
              } 
            }
          }
          pageInfo { 
            endCursor 
            hasNextPage 
            startCursor 
          }
        }
      }
      """;
    
    public const string ShopPolicies = "query { shop { shopPolicies { id title updatedAt } } }";
    
    public const string MetaobjectDefinitions =
      """
      query ($after: String, $limit: Int!) {
        metaobjectDefinitions(first: $limit, after: $after) {
          nodes { name type capabilities { translatable { enabled } } }
          pageInfo { endCursor hasNextPage }
        }
      }
      """;
    
    public const string MetaobjectsByType =
      """
      query ($type: String!, $query: String, $after: String, $limit: Int!) {
        metaobjects(type: $type, query: $query, first: $limit, after: $after) {
          nodes { id displayName updatedAt }
          pageInfo { endCursor hasNextPage }
        }
      }
      """;
    
    public const string RelatedContent =
      """
      query ($id: ID!) {
        node(id: $id) {
          id
          ... on HasMetafields {
            metafields(first: 250) { nodes { id type value } }
          }
          ... on Metaobject {
            fields { type value }
          }
          ... on Product {
            templateSuffix
            media(first: 250) { nodes { id mediaContentType } }
          }
          ... on Collection { templateSuffix }
          ... on Page { templateSuffix }
          ... on Article { templateSuffix }
          ... on Blog { templateSuffix }
        }
      }
      """;
    
    public const string ThemeFiles =
      """
      query ($id: ID!, $after: String, $limit: Int!) {
        theme(id: $id) {
          files(first: $limit, after: $after) {
            nodes { filename updatedAt }
            pageInfo { endCursor hasNextPage }
          }
        }
      }
      """;
}
