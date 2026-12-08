namespace AmazonIotSitewise.Requests.Cancel;

/// <summary>
/// The inputs of the CancelQuery operation.
/// </summary>
public sealed record CancelQueryRequest
{
    /// <summary>
    /// The name of the workspace associated with the query.
    /// </summary>
    public required string WorkspaceName { get; init; }

    /// <summary>
    /// The unique identifier for the query execution to cancel.
    /// </summary>
    public required string QueryId { get; init; }
}
