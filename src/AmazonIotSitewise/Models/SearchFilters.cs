using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Extensions;
using AmazonIotSitewise.Core.Models;

namespace AmazonIotSitewise.Models;

public record SearchFilters
{
    /// <summary>
    /// Restricts the search to these time series.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timeSeriesIds")]
    public IReadOnlyList<string>? TimeSeriesIds { get; init; }

    /// <summary>
    /// Restricts the search to these datasets.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("datasetIds")]
    public IReadOnlyList<string>? DatasetIds { get; init; }

    /// <summary>
    /// Restricts the search to these time intervals.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timeIntervals")]
    public IReadOnlyList<TimeInterval>? TimeIntervals { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SearchFilters? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TimeSeriesIds.ValueEquals(other.TimeSeriesIds)
            && DatasetIds.ValueEquals(other.DatasetIds)
            && TimeIntervals.ValueEquals(other.TimeIntervals)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TimeSeriesIds);
        hash.AddValue(DatasetIds);
        hash.AddValue(TimeIntervals);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
