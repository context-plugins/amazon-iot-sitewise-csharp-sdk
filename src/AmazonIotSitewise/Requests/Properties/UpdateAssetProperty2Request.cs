using AmazonIotSitewise.Models;

namespace AmazonIotSitewise.Requests.Properties;

/// <summary>
/// The inputs of the UpdateAssetProperty2 operation.
/// </summary>
public sealed record UpdateAssetProperty2Request
{
    /// <summary>
    /// The ID of the asset to be updated. This can be either the actual ID in UUID format, or else externalId: followed by the external ID, if it has one. For more information, see Referencing objects with external IDs in the IoT SiteWise User Guide.
    /// </summary>
    public required string AssetId { get; init; }

    /// <summary>
    /// The ID of the asset property to be updated. This can be either the actual ID in UUID format, or else externalId: followed by the external ID, if it has one. For more information, see Referencing objects with external IDs in the IoT SiteWise User Guide.
    /// </summary>
    public required string PropertyId { get; init; }

    public AssetsPropertiesRequest? Body { get; init; }
}
