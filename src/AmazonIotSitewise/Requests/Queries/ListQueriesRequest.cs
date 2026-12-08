namespace AmazonIotSitewise.Requests.Queries;

/// <summary>
/// The inputs of the ListQueries operation.
/// </summary>
public sealed record ListQueriesRequest
{
    /// <summary>
    /// The name of the workspace to list queries for.
    /// </summary>
    public required string WorkspaceName { get; init; }

    /// <summary>
    /// An optional filter to return only queries with the specified status. The value must be one of the supported query statuses: SUBMITTED, RUNNING, COMPLETED, FAILED, CANCELED, or CANCELING.
    /// </summary>
    public string? Filter { get; init; }

    /// <summary>
    /// The maximum number of results to return for each paginated request.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The token to be used for the next set of paginated results.
    /// </summary>
    public string? NextToken { get; init; }
}
