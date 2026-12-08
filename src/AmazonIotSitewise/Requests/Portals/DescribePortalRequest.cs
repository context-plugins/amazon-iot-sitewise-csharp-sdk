namespace AmazonIotSitewise.Requests.Portals;

/// <summary>
/// The inputs of the DescribePortal operation.
/// </summary>
public sealed record DescribePortalRequest
{
    /// <summary>
    /// The ID of the portal.
    /// </summary>
    public required string PortalId { get; init; }
}
