namespace AmazonIotSitewise.Requests.Assets;

/// <summary>
/// The inputs of the ListProjectAssets operation.
/// </summary>
public sealed record ListProjectAssetsRequest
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
