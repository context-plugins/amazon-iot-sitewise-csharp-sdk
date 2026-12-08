using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Models;

namespace AmazonIotSitewise.Models;

public record SiemensIe
{
    /// <summary>
    /// The name of the IoT Thing for your SiteWise Edge gateway.
    /// </summary>
    [JsonPropertyName("iotCoreThingName")]
    public required string IotCoreThingName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
