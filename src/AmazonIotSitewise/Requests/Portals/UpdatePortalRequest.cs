using AmazonIotSitewise.Models;

namespace AmazonIotSitewise.Requests.Portals;

/// <summary>
/// The inputs of the UpdatePortal operation.
/// </summary>
public sealed record UpdatePortalRequest
{
    /// <summary>
    /// The ID of the portal to update.
    /// </summary>
    public required string PortalId { get; init; }

    public PortalsRequestUpdatePortal? Body { get; init; }
}
