using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Extensions;
using AmazonIotSitewise.Core.Models;

namespace AmazonIotSitewise.Models;

public record BatchDisassociateProjectAssetsResponse
{
    /// <summary>
    /// A list of associated error information, if any.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("errors")]
    public IReadOnlyList<AssetErrorDetails>? Errors { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BatchDisassociateProjectAssetsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Errors.ValueEquals(other.Errors)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Errors);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
