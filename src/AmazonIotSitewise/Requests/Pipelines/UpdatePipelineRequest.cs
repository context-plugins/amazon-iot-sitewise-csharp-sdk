using AmazonIotSitewise.Models;

namespace AmazonIotSitewise.Requests.Pipelines;

/// <summary>
/// The inputs of the UpdatePipeline operation.
/// </summary>
public sealed record UpdatePipelineRequest
{
    /// <summary>
    /// The name of the workspace.
    /// </summary>
    public required string WorkspaceName { get; init; }

    /// <summary>
    /// The name of the pipeline to update.
    /// </summary>
    public required string PipelineName { get; init; }

    public WorkspacesPipelinesRequestUpdatePipeline? Body { get; init; }
}
