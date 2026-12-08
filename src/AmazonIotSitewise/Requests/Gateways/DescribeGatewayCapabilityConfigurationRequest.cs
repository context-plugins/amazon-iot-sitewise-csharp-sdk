namespace AmazonIotSitewise.Requests.Gateways;

/// <summary>
/// The inputs of the DescribeGatewayCapabilityConfiguration operation.
/// </summary>
public sealed record DescribeGatewayCapabilityConfigurationRequest
{
    /// <summary>
    /// The ID of the gateway that defines the capability configuration.
    /// </summary>
    public required string GatewayId { get; init; }

    /// <summary>
    /// The namespace of the capability configuration. For example, if you configure OPC UA sources for an MQTT-enabled gateway, your OPC-UA capability configuration has the namespace iotsitewise:opcuacollector:3.
    /// </summary>
    public required string CapabilityNamespace { get; init; }
}
