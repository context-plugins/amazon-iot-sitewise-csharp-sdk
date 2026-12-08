using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Models;
using AmazonIotSitewise.Models.Enums;

namespace AmazonIotSitewise.Models;

public record UpdateGatewayCapabilityConfigurationResponse
{
    /// <summary>
    /// The namespace of the gateway capability.
    /// </summary>
    [JsonPropertyName("capabilityNamespace")]
    public required string CapabilityNamespace
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The synchronization status of the gateway capability configuration. The sync status can be one of the following: IN_SYNC - The gateway is running with the latest configuration. OUT_OF_SYNC - The gateway hasn't received the latest configuration. SYNC_FAILED - The gateway rejected the latest configuration. UNKNOWN - The gateway hasn't reported its sync status. NOT_APPLICABLE - The gateway doesn't support this capability. This is most common when integrating partner data sources, because the data integration is handled externally by the partner. After you update a capability configuration, its sy
    /// </summary>
    [JsonPropertyName("capabilitySyncStatus")]
    public required CapabilitySyncStatusUpdateGatewayCapabilityConfigurationResponse CapabilitySyncStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
