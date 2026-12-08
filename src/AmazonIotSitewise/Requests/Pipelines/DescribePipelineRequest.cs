namespace AmazonIotSitewise.Requests.Pipelines;

/// <summary>
/// The inputs of the DescribePipeline operation.
/// </summary>
public sealed record DescribePipelineRequest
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
    /// The version number of the pipeline to retrieve. If not specified, returns the latest version.
    /// </summary>
    public string? Version { get; init; }
}
