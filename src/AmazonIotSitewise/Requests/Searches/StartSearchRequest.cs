using AmazonIotSitewise.Models;

namespace AmazonIotSitewise.Requests.Searches;

/// <summary>
/// The inputs of the StartSearch operation.
/// </summary>
public sealed record StartSearchRequest
{
    /// <summary>
    /// The name of the workspace whose data is searched.
    /// </summary>
    public required string WorkspaceName { get; init; }

    public WorkspacesSearchesRequest? Body { get; init; }
}
