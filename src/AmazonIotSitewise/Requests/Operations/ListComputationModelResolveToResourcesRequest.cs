namespace AmazonIotSitewise.Requests.Operations;

/// <summary>
/// The inputs of the ListComputationModelResolveToResources operation.
/// </summary>
public sealed record ListComputationModelResolveToResourcesRequest
{
    /// <summary>
    /// The ID of the computation model for which to list resolved resources.
    /// </summary>
    public required string ComputationModelId { get; init; }

    /// <summary>
    /// The token used for the next set of paginated results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results returned for each paginated request.
    /// </summary>
    public int? MaxResults { get; init; }
}
