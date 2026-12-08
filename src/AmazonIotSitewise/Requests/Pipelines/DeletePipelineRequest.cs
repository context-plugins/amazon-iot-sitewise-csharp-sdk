namespace AmazonIotSitewise.Requests.Pipelines;

/// <summary>
/// The inputs of the DeletePipeline operation.
/// </summary>
public sealed record DeletePipelineRequest
{
    /// <summary>
    /// The name of the workspace.
    /// </summary>
    public required string WorkspaceName { get; init; }

    /// <summary>
    /// The name of the pipeline to delete.
    /// </summary>
    public required string PipelineName { get; init; }
}
