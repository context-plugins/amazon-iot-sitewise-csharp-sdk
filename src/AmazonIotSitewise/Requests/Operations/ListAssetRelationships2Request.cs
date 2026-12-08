using AmazonIotSitewise.Models.Enums;

namespace AmazonIotSitewise.Requests.Operations;

/// <summary>
/// The inputs of the ListAssetRelationships2 operation.
/// </summary>
public sealed record ListAssetRelationships2Request
{
    /// <summary>
    /// The ID of the asset. This can be either the actual ID in UUID format, or else externalId: followed by the external ID, if it has one. For more information, see Referencing objects with external IDs in the IoT SiteWise User Guide.
    /// </summary>
    public required string AssetId { get; init; }

    /// <summary>
    /// The type of traversal to use to identify asset relationships. Choose the following option: PATH_TO_ROOT – Identify the asset's parent assets up to the root asset. The asset that you specify in assetId is the first result in the list of assetRelationshipSummaries, and the root asset is the last result.
    /// </summary>
    public required TraversalType TraversalType { get; init; }

    /// <summary>
    /// The token to be used for the next set of paginated results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return for each paginated request.
    /// </summary>
    public int? MaxResults { get; init; }
}
