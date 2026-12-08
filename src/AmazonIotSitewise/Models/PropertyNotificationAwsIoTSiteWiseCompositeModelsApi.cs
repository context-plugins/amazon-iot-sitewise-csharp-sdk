using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Models;
using AmazonIotSitewise.Models.Enums;

namespace AmazonIotSitewise.Models;

public record PropertyNotificationAwsIoTSiteWiseCompositeModelsApi
{
    /// <summary>
    /// The MQTT topic to which IoT SiteWise publishes property value update notifications.
    /// </summary>
    [JsonPropertyName("topic")]
    public required string Topic
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The current notification state.
    /// </summary>
    [JsonPropertyName("state")]
    public required StatePropertyNotification State
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
