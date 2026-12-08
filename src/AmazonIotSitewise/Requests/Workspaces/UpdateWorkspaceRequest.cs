using AmazonIotSitewise.Models;

namespace AmazonIotSitewise.Requests.Workspaces;

/// <summary>
/// The inputs of the UpdateWorkspace operation.
/// </summary>
public sealed record UpdateWorkspaceRequest
{
    /// <summary>
    /// The name of the workspace to update.
    /// </summary>
    public required string WorkspaceName { get; init; }

    public WorkspacesRequestUpdateWorkspace? Body { get; init; }
}
