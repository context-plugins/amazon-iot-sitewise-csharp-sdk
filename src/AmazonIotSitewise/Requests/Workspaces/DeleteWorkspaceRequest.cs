namespace AmazonIotSitewise.Requests.Workspaces;

/// <summary>
/// The inputs of the DeleteWorkspace operation.
/// </summary>
public sealed record DeleteWorkspaceRequest
{
    /// <summary>
    /// The name of the workspace to delete.
    /// </summary>
    public required string WorkspaceName { get; init; }

    /// <summary>
    /// A unique, case-sensitive identifier that you provide to ensure that the request is idempotent. If you retry a request that completed successfully using the same client token, the retry succeeds without performing any further actions.
    /// </summary>
    public string? ClientToken { get; init; }
}
