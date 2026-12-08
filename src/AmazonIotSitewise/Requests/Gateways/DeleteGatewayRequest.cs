namespace AmazonIotSitewise.Requests.Gateways;

/// <summary>
/// The inputs of the DeleteGateway operation.
/// </summary>
public sealed record DeleteGatewayRequest
{
    /// <summary>
    /// The ID of the gateway to delete.
    /// </summary>
    public required string GatewayId { get; init; }
}
