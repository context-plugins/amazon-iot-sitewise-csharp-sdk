using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Extensions;
using AmazonIotSitewise.Core.Models;

namespace AmazonIotSitewise.Models;

public record BatchPutAssetPropertyValueResponse
{
    /// <summary>
    /// A list of the errors (if any) associated with the batch put request. Each error entry contains the entryId of the entry that failed.
    /// </summary>
    [JsonPropertyName("errorEntries")]
    public required IReadOnlyList<BatchPutAssetPropertyErrorEntry> ErrorEntries
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BatchPutAssetPropertyValueResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ErrorEntries.ValueEquals(other.ErrorEntries)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ErrorEntries);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
