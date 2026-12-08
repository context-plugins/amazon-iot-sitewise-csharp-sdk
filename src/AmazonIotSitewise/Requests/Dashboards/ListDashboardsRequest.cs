namespace AmazonIotSitewise.Requests.Dashboards;

/// <summary>
/// The inputs of the ListDashboards operation.
/// </summary>
public sealed record ListDashboardsRequest
{
    /// <summary>
    /// The ID of the project.
    /// </summary>
    public required string ProjectId { get; init; }

    /// <summary>
    /// The token to be used for the next set of paginated results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return for each paginated request. Default: 50
    /// </summary>
    public int? MaxResults { get; init; }
}
