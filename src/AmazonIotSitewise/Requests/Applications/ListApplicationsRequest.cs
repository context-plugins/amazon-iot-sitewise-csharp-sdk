namespace AmazonIotSitewise.Requests.Applications;

/// <summary>
/// The inputs of the ListApplications operation.
/// </summary>
public sealed record ListApplicationsRequest
{
    /// <summary>
    /// Maximum number of results to return
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// Next Page Token
    /// </summary>
    public string? NextToken { get; init; }
}
