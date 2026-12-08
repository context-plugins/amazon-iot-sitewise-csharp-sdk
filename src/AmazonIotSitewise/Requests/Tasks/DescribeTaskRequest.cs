namespace AmazonIotSitewise.Requests.Tasks;

/// <summary>
/// The inputs of the DescribeTask operation.
/// </summary>
public sealed record DescribeTaskRequest
{
    /// <summary>
    /// The name of the workspace.
    /// </summary>
    public required string WorkspaceName { get; init; }

    /// <summary>
    /// The name of the task.
    /// </summary>
    public required string TaskName { get; init; }

    /// <summary>
    /// The version number of the task to retrieve. If not specified, returns the latest version.
    /// </summary>
    public string? Version { get; init; }
}
