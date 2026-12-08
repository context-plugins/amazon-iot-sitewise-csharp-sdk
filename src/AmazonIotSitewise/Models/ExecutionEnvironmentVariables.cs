using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Extensions;
using AmazonIotSitewise.Core.Models;

namespace AmazonIotSitewise.Models;

public record ExecutionEnvironmentVariables
{
    /// <summary>
    /// Global environment variables that apply to all compute nodes in the pipeline execution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("global")]
    public IReadOnlyDictionary<string, string>? Global
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Per-compute-node environment variable overrides. Each entry maps a compute node name to its environment variable overrides.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("computeNodes")]
    public IReadOnlyDictionary<string, string>? ComputeNodes
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ExecutionEnvironmentVariables? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Global.ValueEquals(other.Global)
            && ComputeNodes.ValueEquals(other.ComputeNodes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Global);
        hash.AddValue(ComputeNodes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
