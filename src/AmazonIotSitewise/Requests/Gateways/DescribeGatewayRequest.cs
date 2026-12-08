namespace AmazonIotSitewise.Requests.Gateways;

/// <summary>
/// The inputs of the DescribeGateway operation.
/// </summary>
public sealed record DescribeGatewayRequest
{
    /// <summary>
    /// The ID of the gateway device.
    /// </summary>
    public required string GatewayId { get; init; }
}
