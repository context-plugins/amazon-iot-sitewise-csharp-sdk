using AmazonIotSitewise.Models;

namespace AmazonIotSitewise.Requests.AssetModelInterfaceRelationship;

/// <summary>
/// The inputs of the PutAssetModelInterfaceRelationship operation.
/// </summary>
public sealed record PutAssetModelInterfaceRelationshipRequest
{
    /// <summary>
    /// The ID of the asset model. This can be either the actual ID in UUID format, or else externalId: followed by the external ID.
    /// </summary>
    public required string AssetModelId { get; init; }

    /// <summary>
    /// The ID of the interface asset model. This can be either the actual ID in UUID format, or else externalId: followed by the external ID.
    /// </summary>
    public required string InterfaceAssetModelId { get; init; }

    public AssetModelsInterfaceAssetModelInterfaceRelationshipRequest? Body { get; init; }
}
