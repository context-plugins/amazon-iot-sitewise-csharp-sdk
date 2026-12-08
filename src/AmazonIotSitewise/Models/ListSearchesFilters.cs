using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Extensions;
using AmazonIotSitewise.Core.Models;
using AmazonIotSitewise.Models.Enums;

namespace AmazonIotSitewise.Models;

public record ListSearchesFilters
{
    /// <summary>
    /// Returns only searches whose status is one of the listed values.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("statusFilter")]
    public IReadOnlyList<StatusFilter>? StatusFilter { get; init; }

    /// <summary>
    /// Returns only searches started at or after this time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startedAfter")]
    public string? StartedAfter { get; init; }

    /// <summary>
    /// Returns only searches started at or before this time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startedBefore")]
    public string? StartedBefore { get; init; }

    /// <summary>
    /// Returns only searches whose groupId is one of the listed values.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("groupIdFilter")]
    public IReadOnlyList<string>? GroupIdFilter { get; init; }

    /// <summary>
    /// Returns only searches whose searchType is one of the listed values.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("searchTypeFilter")]
    public IReadOnlyList<SearchTypeFilter>? SearchTypeFilter { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListSearchesFilters? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return StatusFilter.ValueEquals(other.StatusFilter)
            && StartedAfter.ValueEquals(other.StartedAfter)
            && StartedBefore.ValueEquals(other.StartedBefore)
            && GroupIdFilter.ValueEquals(other.GroupIdFilter)
            && SearchTypeFilter.ValueEquals(other.SearchTypeFilter)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(StatusFilter);
        hash.AddValue(StartedAfter);
        hash.AddValue(StartedBefore);
        hash.AddValue(GroupIdFilter);
        hash.AddValue(SearchTypeFilter);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
