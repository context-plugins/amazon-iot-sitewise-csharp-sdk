using AmazonIotSitewise.Models;
using AmazonIotSitewise.Models.Enums;

namespace AmazonIotSitewise.Requests.AssetModels;

/// <summary>
/// The inputs of the UpdateAssetModel operation.
/// </summary>
public sealed record UpdateAssetModelRequest
{
    /// <summary>
    /// The ID of the asset model to update. This can be either the actual ID in UUID format, or else externalId: followed by the external ID, if it has one. For more information, see Referencing objects with external IDs in the IoT SiteWise User Guide.
    /// </summary>
    public required string AssetModelId { get; init; }

    /// <summary>
    /// The expected current entity tag (ETag) for the asset model’s latest or active version (specified using matchForVersionType). The update request is rejected if the tag does not match the latest or active version's current entity tag. See Optimistic locking for asset model writes in the IoT SiteWise User Guide.
    /// </summary>
    public string? IfMatch { get; init; }

    /// <summary>
    /// Accepts * to reject the update request if an active version (specified using matchForVersionType as ACTIVE) already exists for the asset model.
    /// </summary>
    public string? IfNoneMatch { get; init; }

    /// <summary>
    /// Specifies the asset model version type (LATEST or ACTIVE) used in conjunction with If-Match or If-None-Match headers to determine the target ETag for the update operation.
    /// </summary>
    public MatchForVersionType? MatchForVersionType { get; init; }

    public AssetModelsRequestUpdateAssetModel? Body { get; init; }
}
