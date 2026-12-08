using AmazonIotSitewise.Models;

namespace AmazonIotSitewise.Requests.Gateways;

/// <summary>
/// The inputs of the CreateGateway operation.
/// </summary>
public sealed record CreateGatewayRequest
{
    public Gateways20200301Request? Body { get; init; }
}
