namespace AmazonIotSitewise.Requests.Executions;

/// <summary>
/// The inputs of the DescribePipelineExecution operation.
/// </summary>
public sealed record DescribePipelineExecutionRequest
{
    /// <summary>
    /// The name of the workspace.
    /// </summary>
    public required string WorkspaceName { get; init; }

    /// <summary>
    /// The name of the pipeline.
    /// </summary>
    public required string PipelineName { get; init; }

    /// <summary>
    /// The unique identifier of the pipeline execution.
    /// </summary>
    public required string PipelineExecutionId { get; init; }

    /// <summary>
    /// The token to be used for the next set of paginated results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of compute nodes to return per request. This is an upper bound; the actual number of results may be less. Default: 50.
    /// </summary>
    public int? MaxResults { get; init; }
}
