using AmazonIotSitewise.Models;

namespace AmazonIotSitewise.Requests.Cancel;

/// <summary>
/// The inputs of the CancelPipelineExecution operation.
/// </summary>
public sealed record CancelPipelineExecutionRequest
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

    public WorkspacesPipelinesExecutionsPipelineExecutionIdCancelRequest? Body { get; init; }
}
