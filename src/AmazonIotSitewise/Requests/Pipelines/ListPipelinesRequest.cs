namespace AmazonIotSitewise.Requests.Pipelines;

/// <summary>
/// The inputs of the ListPipelines operation.
/// </summary>
public sealed record ListPipelinesRequest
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
