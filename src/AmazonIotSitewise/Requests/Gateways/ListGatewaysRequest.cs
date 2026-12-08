namespace AmazonIotSitewise.Requests.Gateways;

/// <summary>
/// The inputs of the ListGateways operation.
/// </summary>
public sealed record ListGatewaysRequest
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
