namespace AmazonIotSitewise.Requests.Portals;

/// <summary>
/// The inputs of the ListPortals operation.
/// </summary>
public sealed record ListPortalsRequest
{
    /// <summary>
    /// The token to be used for the next set of paginated results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return for each paginated request. Default: 50
    /// </summary>
    public int? MaxResults { get; init; }
}
