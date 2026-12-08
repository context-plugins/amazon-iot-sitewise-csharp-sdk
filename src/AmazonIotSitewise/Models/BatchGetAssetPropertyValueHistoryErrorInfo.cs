using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Models;
using AmazonIotSitewise.Models.Enums;

namespace AmazonIotSitewise.Models;

public record BatchGetAssetPropertyValueHistoryErrorInfo
{
    /// <summary>
    /// The error code.
    /// </summary>
    [JsonPropertyName("errorCode")]
    public required ErrorCodeAwsIoTSiteWisePropertiesApi ErrorCode
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The date the error occurred, in Unix epoch time.
    /// </summary>
    [JsonPropertyName("errorTimestamp")]
    public required DateTimeOffset ErrorTimestamp { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
