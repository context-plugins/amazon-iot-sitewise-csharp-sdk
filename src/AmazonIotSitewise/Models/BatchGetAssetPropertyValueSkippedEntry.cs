using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Models;
using AmazonIotSitewise.Models.Enums;

namespace AmazonIotSitewise.Models;

public record BatchGetAssetPropertyValueSkippedEntry
{
    /// <summary>
    /// The ID of the entry.
    /// </summary>
    [JsonPropertyName("entryId")]
    public required string EntryId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The completion status of each entry that is associated with the BatchGetAssetPropertyValue request.
    /// </summary>
    [JsonPropertyName("completionStatus")]
    public required CompletionStatusBatchGetAssetPropertyValueSkippedEntry CompletionStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("errorInfo")]
    public BatchGetAssetPropertyValueErrorInfo? ErrorInfo { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
