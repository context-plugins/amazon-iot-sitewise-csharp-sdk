using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Extensions;
using AmazonIotSitewise.Core.Models;

namespace AmazonIotSitewise.Models;

public record DescribeGatewayResponse
{
    /// <summary>
    /// The ID of the gateway device.
    /// </summary>
    [JsonPropertyName("gatewayId")]
    public required string GatewayId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the gateway.
    /// </summary>
    [JsonPropertyName("gatewayName")]
    public required string GatewayName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the gateway, which has the following format. arn:${Partition}:iotsitewise:${Region}:${Account}:gateway/${GatewayId}
    /// </summary>
    [JsonPropertyName("gatewayArn")]
    public required string GatewayArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("gatewayPlatform")]
    public GatewayPlatform? GatewayPlatform { get; init; }

    /// <summary>
    /// The version of the gateway. A value of 3 indicates an MQTT-enabled, V3 gateway, while 2 indicates a Classic streams, V2 gateway.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("gatewayVersion")]
    public string? GatewayVersion { get; init; }

    /// <summary>
    /// A list of gateway capability summaries that each contain a namespace and status. Each gateway capability defines data sources for the gateway. To retrieve a capability configuration's definition, use DescribeGatewayCapabilityConfiguration.
    /// </summary>
    [JsonPropertyName("gatewayCapabilitySummaries")]
    public required IReadOnlyList<GatewayCapabilitySummary> GatewayCapabilitySummaries
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The date the gateway was created, in Unix epoch time.
    /// </summary>
    [JsonPropertyName("creationDate")]
    public required DateTimeOffset CreationDate { get; init; }

    /// <summary>
    /// The date the gateway was last updated, in Unix epoch time.
    /// </summary>
    [JsonPropertyName("lastUpdateDate")]
    public required DateTimeOffset LastUpdateDate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeGatewayResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return GatewayId.ValueEquals(other.GatewayId)
            && GatewayName.ValueEquals(other.GatewayName)
            && GatewayArn.ValueEquals(other.GatewayArn)
            && GatewayPlatform.ValueEquals(other.GatewayPlatform)
            && GatewayVersion.ValueEquals(other.GatewayVersion)
            && GatewayCapabilitySummaries.ValueEquals(other.GatewayCapabilitySummaries)
            && CreationDate.ValueEquals(other.CreationDate)
            && LastUpdateDate.ValueEquals(other.LastUpdateDate)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(GatewayId);
        hash.AddValue(GatewayName);
        hash.AddValue(GatewayArn);
        hash.AddValue(GatewayPlatform);
        hash.AddValue(GatewayVersion);
        hash.AddValue(GatewayCapabilitySummaries);
        hash.AddValue(CreationDate);
        hash.AddValue(LastUpdateDate);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
