using Apps.Shopify.Invocables;
using Apps.Shopify.Models.Entities.Resource;
using Apps.Shopify.Models.Response.Pagination;
using Blackbird.Applications.Sdk.Common.Exceptions;
using Blackbird.Applications.Sdk.Common.Invocation;
using GraphQL;

namespace Apps.Shopify.Helper;

public class ContentIdResolver(InvocationContext invocationContext) : ShopifyInvocable(invocationContext)
{
    public async Task<string> Resolve(string contentIdOrUrl)
    {
        string value = contentIdOrUrl.Trim();
        if (value.StartsWith("gid://shopify/", StringComparison.Ordinal))
            return value;

        if (!Uri.TryCreate(value, UriKind.Absolute, out var uri))
            throw new PluginMisconfigurationException("Provide a Shopify content ID (gid://shopify/...) or a full storefront URL");

        var segments = uri.Segments.Select(x => Uri.UnescapeDataString(x.Trim('/'))).Where(x => x.Length > 0).ToList();

        string[] handleRoutes = ["products", "pages", "collections"];
        foreach (var route in handleRoutes)
        {
            var handles = SegmentsAfter(segments, route);
            if (handles.Count > 0)
                return await FindIdByHandle(route, handles[0]);
        }

        var blogHandles = SegmentsAfter(segments, "blogs");
        return blogHandles.Count switch
        {
            > 1 => await FindIdByHandle("articles", blogHandles[1], blogHandles[0]),
            1 => await FindIdByHandle("blogs", blogHandles[0]),
            _ => throw new PluginMisconfigurationException("Only product, collection, page, blog and article URLs are supported")
        };
    }

    private static List<string> SegmentsAfter(List<string> segments, string route)
    {
        int index = segments.IndexOf(route);
        return index < 0 ? [] : segments.Skip(index + 1).ToList();
    }

    private async Task<string> FindIdByHandle(string connection, string handle, string? blogHandle = null)
    {
        string fields = blogHandle is null ? "id handle" : "id handle blog { handle }";
        var request = new GraphQLRequest
        {
            Query = $"query ($query: String!) {{ {connection}(first: 10, query: $query) {{ nodes {{ {fields} }} }} }}",
            Variables = new { query = new QueryBuilder().AddEquals("handle", handle).Build() }
        };

        var response = await Client.ExecuteWithErrorHandling<Dictionary<string, PaginationData<HandleEntity>>>(request);
        
        var match = response[connection].Nodes.FirstOrDefault(x =>
            x.Handle.Equals(handle, StringComparison.OrdinalIgnoreCase) &&
            (blogHandle is null || x.Blog?.Handle.Equals(blogHandle, StringComparison.OrdinalIgnoreCase) == true));

        return match?.Id ?? throw new PluginMisconfigurationException($"Could not find '{handle}' in {connection}");
    }
}