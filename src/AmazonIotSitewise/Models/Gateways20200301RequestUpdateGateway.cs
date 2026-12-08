using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Models;

namespace AmazonIotSitewise.Models;

public record Gateways20200301RequestUpdateGateway
{
    /// <summary>
    /// A unique name for the gateway.
    /// </summary>
    [JsonPropertyName("gatewayName")]
    public required string GatewayName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
