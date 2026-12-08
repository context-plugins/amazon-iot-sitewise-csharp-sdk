namespace AmazonIotSitewise.Requests.CompositeModels;

/// <summary>
/// The inputs of the DescribeAssetModelCompositeModel operation.
/// </summary>
public sealed record DescribeAssetModelCompositeModelRequest
{
    /// <summary>
    /// The ID of the asset model. This can be either the actual ID in UUID format, or else externalId: followed by the external ID, if it has one. For more information, see Referencing objects with external IDs in the IoT SiteWise User Guide.
    /// </summary>
    public required string AssetModelId { get; init; }

    /// <summary>
    /// The ID of a composite model on this asset model. This can be either the actual ID in UUID format, or else externalId: followed by the external ID, if it has one. For more information, see Referencing objects with external IDs in the IoT SiteWise User Guide.
    /// </summary>
    public required string AssetModelCompositeModelId { get; init; }

    /// <summary>
    /// The version alias that specifies the latest or active version of the asset model. The details are returned in the response. The default value is LATEST. See Asset model versions in the IoT SiteWise User Guide.
    /// </summary>
    public string? AssetModelVersion { get; init; }
}
