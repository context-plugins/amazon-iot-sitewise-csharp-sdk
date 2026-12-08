using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Extensions;
using AmazonIotSitewise.Core.Models;

namespace AmazonIotSitewise.Models;

public record DescribeComputationModelExecutionSummaryResponse
{
    /// <summary>
    /// The ID of the computation model.
    /// </summary>
    [JsonPropertyName("computationModelId")]
    public required string ComputationModelId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resolveTo")]
    public ResolveTo? ResolveTo { get; init; }

    /// <summary>
    /// Contains the execution summary of the computation model.
    /// </summary>
    [JsonPropertyName("computationModelExecutionSummary")]
    public required IReadOnlyDictionary<string, string> ComputationModelExecutionSummary
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeComputationModelExecutionSummaryResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ComputationModelId.ValueEquals(other.ComputationModelId)
            && ResolveTo.ValueEquals(other.ResolveTo)
            && ComputationModelExecutionSummary.ValueEquals(other.ComputationModelExecutionSummary)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ComputationModelId);
        hash.AddValue(ResolveTo);
        hash.AddValue(ComputationModelExecutionSummary);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
