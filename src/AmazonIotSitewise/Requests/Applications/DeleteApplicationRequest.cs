namespace AmazonIotSitewise.Requests.Applications;

/// <summary>
/// The inputs of the DeleteApplication operation.
/// </summary>
public sealed record DeleteApplicationRequest
{
    /// <summary>
    /// Name of the workspace to associate with the underlying Application
    /// </summary>
    public required string WorkspaceName { get; init; }

    /// <summary>
    /// ID of the Application to delete
    /// </summary>
    public required string Id { get; init; }
}
