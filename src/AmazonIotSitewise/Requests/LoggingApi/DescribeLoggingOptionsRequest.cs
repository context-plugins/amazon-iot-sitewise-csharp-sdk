namespace AmazonIotSitewise.Requests.LoggingApi;

/// <summary>
/// The inputs of the DescribeLoggingOptions operation.
/// </summary>
public sealed record DescribeLoggingOptionsRequest
{
    /// <summary>
    /// The name of the workspace.
    /// </summary>
    public string? WorkspaceName { get; init; }
}
