namespace AmazonIotSitewise.Requests.AssetModelInterfaceRelationship;

/// <summary>
/// The inputs of the DeleteAssetModelInterfaceRelationship operation.
/// </summary>
public sealed record DeleteAssetModelInterfaceRelationshipRequest
{
    /// <summary>
    /// The ID of the asset model. This can be either the actual ID in UUID format, or else externalId: followed by the external ID.
    /// </summary>
    public required string AssetModelId { get; init; }

    /// <summary>
    /// The ID of the interface asset model. This can be either the actual ID in UUID format, or else externalId: followed by the external ID.
    /// </summary>
    public required string InterfaceAssetModelId { get; init; }

    /// <summary>
    /// A unique case-sensitive identifier that you can provide to ensure the idempotency of the request. Don't reuse this client token if a new idempotent request is required.
    /// </summary>
    public string? ClientToken { get; init; }
}
