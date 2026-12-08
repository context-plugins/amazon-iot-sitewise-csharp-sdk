namespace AmazonIotSitewise.Requests.Operations;

/// <summary>
/// The inputs of the GetQueryResults operation.
/// </summary>
public sealed record GetQueryResultsRequest
{
    /// <summary>
    /// The name of the workspace associated with the query.
    /// </summary>
    public required string WorkspaceName { get; init; }

    /// <summary>
    /// The unique identifier for the query execution.
    /// </summary>
    public required string QueryId { get; init; }

    /// <summary>
    /// The maximum number of results to return for each paginated request.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The token to be used for the next set of paginated results.
    /// </summary>
    public string? NextToken { get; init; }
}
