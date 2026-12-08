namespace AmazonIotSitewise.Requests.Projects;

/// <summary>
/// The inputs of the ListProjects operation.
/// </summary>
public sealed record ListProjectsRequest
{
    /// <summary>
    /// The ID of the portal.
    /// </summary>
    public required string PortalId { get; init; }

    /// <summary>
    /// The token to be used for the next set of paginated results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return for each paginated request. Default: 50
    /// </summary>
    public int? MaxResults { get; init; }
}
