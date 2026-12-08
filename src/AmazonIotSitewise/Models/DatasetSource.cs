using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Models;
using AmazonIotSitewise.Models.Enums;

namespace AmazonIotSitewise.Models;

public record DatasetSource
{
    /// <summary>
    /// The type of data source for the dataset.
    /// </summary>
    [JsonPropertyName("sourceType")]
    public required SourceType SourceType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The format of the dataset source associated with the dataset.
    /// </summary>
    [JsonPropertyName("sourceFormat")]
    public required SourceFormat SourceFormat
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sourceDetail")]
    public SourceDetail? SourceDetail { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
