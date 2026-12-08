namespace AmazonIotSitewise.Requests.Searches;

/// <summary>
/// The inputs of the DescribeSearch operation.
/// </summary>
public sealed record DescribeSearchRequest
{
    /// <summary>
    /// The name of the workspace the search belongs to.
    /// </summary>
    public required string WorkspaceName { get; init; }

    /// <summary>
    /// The identifier of the search to describe.
    /// </summary>
    public required string SearchId { get; init; }
}
