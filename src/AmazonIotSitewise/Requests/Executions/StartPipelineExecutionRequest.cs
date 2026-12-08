using AmazonIotSitewise.Models;

namespace AmazonIotSitewise.Requests.Executions;

/// <summary>
/// The inputs of the StartPipelineExecution operation.
/// </summary>
public sealed record StartPipelineExecutionRequest
{
    /// <summary>
    /// The name of the workspace containing the pipeline.
    /// </summary>
    public required string WorkspaceName { get; init; }

    /// <summary>
    /// The name of the pipeline to execute.
    /// </summary>
    public required string PipelineName { get; init; }

    public WorkspacesPipelinesExecutionsRequest? Body { get; init; }
}
