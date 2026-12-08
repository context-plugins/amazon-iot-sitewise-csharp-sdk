using AmazonIotSitewise.Models.Enums;

namespace AmazonIotSitewise.Requests.CompositeModels;

/// <summary>
/// The inputs of the DeleteAssetModelCompositeModel operation.
/// </summary>
public sealed record DeleteAssetModelCompositeModelRequest
{
    /// <summary>
    /// The ID of the asset model, in UUID format.
    /// </summary>
    public required string AssetModelId { get; init; }

    /// <summary>
    /// The ID of a composite model on this asset model.
    /// </summary>
    public required string AssetModelCompositeModelId { get; init; }

    /// <summary>
    /// A unique case-sensitive identifier that you can provide to ensure the idempotency of the request. Don't reuse this client token if a new idempotent request is required.
    /// </summary>
    public string? ClientToken { get; init; }

    /// <summary>
    /// The expected current entity tag (ETag) for the asset model’s latest or active version (specified using matchForVersionType). The delete request is rejected if the tag does not match the latest or active version's current entity tag. See Optimistic locking for asset model writes in the IoT SiteWise User Guide.
    /// </summary>
    public string? IfMatch { get; init; }

    /// <summary>
    /// Accepts * to reject the delete request if an active version (specified using matchForVersionType as ACTIVE) already exists for the asset model.
    /// </summary>
    public string? IfNoneMatch { get; init; }

    /// <summary>
    /// Specifies the asset model version type (LATEST or ACTIVE) used in conjunction with If-Match or If-None-Match headers to determine the target ETag for the delete operation.
    /// </summary>
    public MatchForVersionType? MatchForVersionType { get; init; }
}
