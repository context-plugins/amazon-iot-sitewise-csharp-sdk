using AmazonIotSitewise.Models;

namespace AmazonIotSitewise.Requests.Portals;

/// <summary>
/// The inputs of the CreatePortal operation.
/// </summary>
public sealed record CreatePortalRequest
{
    public PortalsRequest? Body { get; init; }
}
