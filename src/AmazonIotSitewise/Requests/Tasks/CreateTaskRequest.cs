using AmazonIotSitewise.Models;

namespace AmazonIotSitewise.Requests.Tasks;

/// <summary>
/// The inputs of the CreateTask operation.
/// </summary>
public sealed record CreateTaskRequest
{
    /// <summary>
    /// The name of the workspace.
    /// </summary>
    public required string WorkspaceName { get; init; }

    public WorkspacesTasksRequest? Body { get; init; }
}
