namespace AmazonIotSitewise.Requests.Tasks;

/// <summary>
/// The inputs of the ListTasks operation.
/// </summary>
public sealed record ListTasksRequest
{
    /// <summary>
    /// The name of the workspace.
    /// </summary>
    public required string WorkspaceName { get; init; }

    /// <summary>
    /// The token to be used for the next set of paginated results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return for each paginated request. Default: 50.
    /// </summary>
    public int? MaxResults { get; init; }
}
