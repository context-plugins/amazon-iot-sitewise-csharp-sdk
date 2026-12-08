namespace AmazonIotSitewise.Requests.Assets;

/// <summary>
/// The inputs of the DescribeAsset operation.
/// </summary>
public sealed record DescribeAssetRequest
{
    /// <summary>
    /// The ID of the asset. This can be either the actual ID in UUID format, or else externalId: followed by the external ID, if it has one. For more information, see Referencing objects with external IDs in the IoT SiteWise User Guide.
    /// </summary>
    public required string AssetId { get; init; }

    /// <summary>
    /// Whether or not to exclude asset properties from the response.
    /// </summary>
    public bool? ExcludeProperties { get; init; }
}
