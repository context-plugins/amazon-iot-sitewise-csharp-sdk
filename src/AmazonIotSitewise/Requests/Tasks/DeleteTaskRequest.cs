namespace AmazonIotSitewise.Requests.Tasks;

/// <summary>
/// The inputs of the DeleteTask operation.
/// </summary>
public sealed record DeleteTaskRequest
{
    /// <summary>
    /// The name of the workspace.
    /// </summary>
    public required string WorkspaceName { get; init; }

    /// <summary>
    /// The name of the task to delete.
    /// </summary>
    public required string TaskName { get; init; }
}
