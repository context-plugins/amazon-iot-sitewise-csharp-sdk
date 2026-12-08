using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Extensions;
using AmazonIotSitewise.Core.Models;

namespace AmazonIotSitewise.Models;

public record Datum
{
    /// <summary>
    /// Indicates if the data point is a scalar value such as integer, string, double, or Boolean.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scalarValue")]
    public string? ScalarValue { get; init; }

    /// <summary>
    /// Indicates if the data point is an array.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("arrayValue")]
    public IReadOnlyList<Datum>? ArrayValue { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rowValue")]
    public Row? RowValue { get; init; }

    /// <summary>
    /// Indicates if the data point is null.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nullValue")]
    public bool? NullValue { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Datum? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ScalarValue.ValueEquals(other.ScalarValue)
            && ArrayValue.ValueEquals(other.ArrayValue)
            && RowValue.ValueEquals(other.RowValue)
            && NullValue.ValueEquals(other.NullValue)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ScalarValue);
        hash.AddValue(ArrayValue);
        hash.AddValue(RowValue);
        hash.AddValue(NullValue);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
