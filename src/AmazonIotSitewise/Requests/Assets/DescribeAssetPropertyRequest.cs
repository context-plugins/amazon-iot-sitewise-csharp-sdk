namespace AmazonIotSitewise.Requests.Assets;

/// <summary>
/// The inputs of the DescribeAssetProperty operation.
/// </summary>
public sealed record DescribeAssetPropertyRequest
{
    /// <summary>
    /// The ID of the asset. This can be either the actual ID in UUID format, or else externalId: followed by the external ID, if it has one. For more information, see Referencing objects with external IDs in the IoT SiteWise User Guide.
    /// </summary>
    public required string AssetId { get; init; }

    /// <summary>
    /// The ID of the asset property. This can be either the actual ID in UUID format, or else externalId: followed by the external ID, if it has one. For more information, see Referencing objects with external IDs in the IoT SiteWise User Guide.
    /// </summary>
    public required string PropertyId { get; init; }
}
