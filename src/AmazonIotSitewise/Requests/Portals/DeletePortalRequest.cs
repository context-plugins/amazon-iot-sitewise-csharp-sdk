namespace AmazonIotSitewise.Requests.Portals;

/// <summary>
/// The inputs of the DeletePortal operation.
/// </summary>
public sealed record DeletePortalRequest
{
    /// <summary>
    /// The ID of the portal to delete.
    /// </summary>
    public required string PortalId { get; init; }

    /// <summary>
    /// A unique case-sensitive identifier that you can provide to ensure the idempotency of the request. Don't reuse this client token if a new idempotent request is required.
    /// </summary>
    public string? ClientToken { get; init; }
}
