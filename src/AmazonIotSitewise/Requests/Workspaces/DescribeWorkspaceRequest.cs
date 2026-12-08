namespace AmazonIotSitewise.Requests.Workspaces;

/// <summary>
/// The inputs of the DescribeWorkspace operation.
/// </summary>
public sealed record DescribeWorkspaceRequest
{
    /// <summary>
    /// The name of the workspace.
    /// </summary>
    public required string WorkspaceName { get; init; }
}
