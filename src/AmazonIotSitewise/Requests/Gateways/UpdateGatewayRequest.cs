using AmazonIotSitewise.Models;

namespace AmazonIotSitewise.Requests.Gateways;

/// <summary>
/// The inputs of the UpdateGateway operation.
/// </summary>
public sealed record UpdateGatewayRequest
{
    /// <summary>
    /// The ID of the gateway to update.
    /// </summary>
    public required string GatewayId { get; init; }

    public Gateways20200301RequestUpdateGateway? Body { get; init; }
}
