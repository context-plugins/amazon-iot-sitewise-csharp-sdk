using AmazonIotSitewise.Models;

namespace AmazonIotSitewise.Requests.Pipelines;

/// <summary>
/// The inputs of the CreatePipeline operation.
/// </summary>
public sealed record CreatePipelineRequest
{
    /// <summary>
    /// The name of the workspace.
    /// </summary>
    public required string WorkspaceName { get; init; }

    public WorkspacesPipelinesRequest? Body { get; init; }
}
