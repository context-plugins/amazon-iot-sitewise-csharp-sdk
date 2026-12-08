using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Extensions;
using AmazonIotSitewise.Core.Models;

namespace AmazonIotSitewise.Models;

public record ListTimeSeriesResponse
{
    /// <summary>
    /// One or more time series summaries to list.
    /// </summary>
    [JsonPropertyName("TimeSeriesSummaries")]
    public required IReadOnlyList<TimeSeriesSummary> TimeSeriesSummaries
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

    /// <summary>
    /// The name of the workspace.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("workspaceName")]
    public string? WorkspaceName { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListTimeSeriesResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TimeSeriesSummaries.ValueEquals(other.TimeSeriesSummaries)
            && NextToken.ValueEquals(other.NextToken)
            && WorkspaceName.ValueEquals(other.WorkspaceName)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TimeSeriesSummaries);
        hash.AddValue(NextToken);
        hash.AddValue(WorkspaceName);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
