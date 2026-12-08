using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Extensions;
using AmazonIotSitewise.Core.Models;

namespace AmazonIotSitewise.Models;

public record ComputationModelDataBindingUsageSummary
{
    /// <summary>
    /// The list of computation model IDs that use this data binding. This allows identification of all computation models affected by changes to the referenced data source.
    /// </summary>
    [JsonPropertyName("computationModelIds")]
    public required IReadOnlyList<string> ComputationModelIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("matchedDataBinding")]
    public required MatchedDataBinding MatchedDataBinding
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ComputationModelDataBindingUsageSummary? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ComputationModelIds.ValueEquals(other.ComputationModelIds)
            && MatchedDataBinding.ValueEquals(other.MatchedDataBinding)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ComputationModelIds);
        hash.AddValue(MatchedDataBinding);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
