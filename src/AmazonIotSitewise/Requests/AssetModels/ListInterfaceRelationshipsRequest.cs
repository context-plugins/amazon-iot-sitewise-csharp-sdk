namespace AmazonIotSitewise.Requests.AssetModels;

/// <summary>
/// The inputs of the ListInterfaceRelationships operation.
/// </summary>
public sealed record ListInterfaceRelationshipsRequest
{
    /// <summary>
    /// The ID of the interface asset model. This can be either the actual ID in UUID format, or else externalId: followed by the external ID.
    /// </summary>
    public required string InterfaceAssetModelId { get; init; }

    /// <summary>
    /// The token to be used for the next set of paginated results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return for each paginated request. Default: 50
    /// </summary>
    public int? MaxResults { get; init; }
}
