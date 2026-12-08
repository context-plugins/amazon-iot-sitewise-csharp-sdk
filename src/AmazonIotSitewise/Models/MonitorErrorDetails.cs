using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Models;
using AmazonIotSitewise.Models.Enums;

namespace AmazonIotSitewise.Models;

public record MonitorErrorDetails
{
    /// <summary>
    /// The error code.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("code")]
    public CodeAwsIoTSiteWisePortalsApi? Code { get; init; }

    /// <summary>
    /// The error message.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("message")]
    public string? Message { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
