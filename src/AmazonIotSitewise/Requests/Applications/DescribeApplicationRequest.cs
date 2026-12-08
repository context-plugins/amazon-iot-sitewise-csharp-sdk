namespace AmazonIotSitewise.Requests.Applications;

/// <summary>
/// The inputs of the DescribeApplication operation.
/// </summary>
public sealed record DescribeApplicationRequest
{
    /// <summary>
    /// Name of the workspace to associate with the underlying Application
    /// </summary>
    public required string WorkspaceName { get; init; }

    /// <summary>
    /// ID of the Application
    /// </summary>
    public required string Id { get; init; }
}
