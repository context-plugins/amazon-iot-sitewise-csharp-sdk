using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Models;
using AmazonIotSitewise.Models.Enums;

namespace AmazonIotSitewise.Models;

public record DetailedError
{
    /// <summary>
    /// The error code.
    /// </summary>
    [JsonPropertyName("code")]
    public required CodeDetailedError Code
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The error message.
    /// </summary>
    [JsonPropertyName("message")]
    public required string Message
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
