namespace AmazonIotSitewise.Requests.Queries;

/// <summary>
/// The inputs of the DescribeQuery operation.
/// </summary>
public sealed record DescribeQueryRequest
{
    /// <summary>
    /// The name of the workspace associated with the query.
    /// </summary>
    public required string WorkspaceName { get; init; }

    /// <summary>
    /// The unique identifier for the query execution.
    /// </summary>
    public required string QueryId { get; init; }
}
