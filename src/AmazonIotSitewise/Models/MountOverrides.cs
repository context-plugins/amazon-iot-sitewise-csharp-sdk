using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Extensions;
using AmazonIotSitewise.Core.Models;

namespace AmazonIotSitewise.Models;

public record MountOverrides
{
    /// <summary>
    /// The mount overrides for each compute node, keyed by compute node name.
    /// </summary>
    [JsonPropertyName("computeNodes")]
    public required IReadOnlyDictionary<string, JsonElement> ComputeNodes
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MountOverrides? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ComputeNodes.ValueEquals(other.ComputeNodes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ComputeNodes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
