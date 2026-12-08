using AmazonIotSitewise.Models;

namespace AmazonIotSitewise.Requests.Gateways;

/// <summary>
/// The inputs of the UpdateGatewayCapabilityConfiguration operation.
/// </summary>
public sealed record UpdateGatewayCapabilityConfigurationRequest
{
    /// <summary>
    /// The ID of the gateway to be updated.
    /// </summary>
    public required string GatewayId { get; init; }

    public GatewaysCapability20200301Request? Body { get; init; }
}
