using AmazonIotSitewise.Models;

namespace AmazonIotSitewise.Requests.Searches;

/// <summary>
/// The inputs of the ListSearches operation.
/// </summary>
public sealed record ListSearchesRequest
{
    /// <summary>
    /// The name of the workspace whose searches are listed.
    /// </summary>
    public required string WorkspaceName { get; init; }

    public WorkspacesSearchesListRequest? Body { get; init; }
}
