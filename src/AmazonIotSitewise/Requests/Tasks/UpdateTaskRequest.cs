using AmazonIotSitewise.Models;

namespace AmazonIotSitewise.Requests.Tasks;

/// <summary>
/// The inputs of the UpdateTask operation.
/// </summary>
public sealed record UpdateTaskRequest
{
    /// <summary>
    /// The name of the workspace.
    /// </summary>
    public required string WorkspaceName { get; init; }

    /// <summary>
    /// The name of the task to update.
    /// </summary>
    public required string TaskName { get; init; }

    public WorkspacesTasksRequestUpdateTask? Body { get; init; }
}
