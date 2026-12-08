using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Extensions;
using AmazonIotSitewise.Core.Models;

namespace AmazonIotSitewise.Models;

public record BatchGetAssetPropertyValueHistoryResponse
{
    /// <summary>
    /// A list of the errors (if any) associated with the batch request. Each error entry contains the entryId of the entry that failed.
    /// </summary>
    [JsonPropertyName("errorEntries")]
    public required IReadOnlyList<BatchGetAssetPropertyValueHistoryErrorEntry> ErrorEntries
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of entries that were processed successfully by this batch request. Each success entry contains the entryId of the entry that succeeded and the latest query result.
    /// </summary>
    [JsonPropertyName("successEntries")]
    public required IReadOnlyList<BatchGetAssetPropertyValueHistorySuccessEntry> SuccessEntries
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of entries that were not processed by this batch request. because these entries had been completely processed by previous paginated requests. Each skipped entry contains the entryId of the entry that skipped.
    /// </summary>
    [JsonPropertyName("skippedEntries")]
    public required IReadOnlyList<BatchGetAssetPropertyValueHistorySkippedEntry> SkippedEntries
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The token for the next set of results, or null if there are no additional results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BatchGetAssetPropertyValueHistoryResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ErrorEntries.ValueEquals(other.ErrorEntries)
            && SuccessEntries.ValueEquals(other.SuccessEntries)
            && SkippedEntries.ValueEquals(other.SkippedEntries)
            && NextToken.ValueEquals(other.NextToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ErrorEntries);
        hash.AddValue(SuccessEntries);
        hash.AddValue(SkippedEntries);
        hash.AddValue(NextToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
