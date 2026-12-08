using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Extensions;
using AmazonIotSitewise.Core.Models;

namespace AmazonIotSitewise.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record ProcessingInput
{
    /// <summary>
    /// List of individual timeseries items to process.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timeseries")]
    public IReadOnlyList<TimeseriesItem>? Timeseries { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dataset")]
    public DatasetItem? Dataset { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ProcessingInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Timeseries.ValueEquals(other.Timeseries)
            && Dataset.ValueEquals(other.Dataset)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Timeseries);
        hash.AddValue(Dataset);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
