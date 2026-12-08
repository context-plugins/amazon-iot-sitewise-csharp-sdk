using AmazonIotSitewise.Models;

namespace AmazonIotSitewise.Requests.Assets;

/// <summary>
/// The inputs of the UpdateAsset operation.
/// </summary>
public sealed record UpdateAssetRequest
{
    /// <summary>
    /// The ID of the asset to update. This can be either the actual ID in UUID format, or else externalId: followed by the external ID, if it has one. For more information, see Referencing objects with external IDs in the IoT SiteWise User Guide.
    /// </summary>
    public required string AssetId { get; init; }

    public AssetsRequestUpdateAsset? Body { get; init; }
}
