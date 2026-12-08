using AmazonIotSitewise.Models;

namespace AmazonIotSitewise.Requests.Queries;

/// <summary>
/// The inputs of the StartQuery operation.
/// </summary>
public sealed record StartQueryRequest
{
    /// <summary>
    /// The name of the workspace to query.
    /// </summary>
    public required string WorkspaceName { get; init; }

    public WorkspacesQueriesRequest? Body { get; init; }
}
