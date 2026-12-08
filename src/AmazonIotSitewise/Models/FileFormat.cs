using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Extensions;
using AmazonIotSitewise.Core.Models;

namespace AmazonIotSitewise.Models;

public record FileFormat
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("csv")]
    public Csv? Csv { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parquet")]
    public IReadOnlyDictionary<string, JsonElement>? Parquet
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mp4")]
    public IReadOnlyDictionary<string, JsonElement>? Mp4
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("annotation")]
    public IReadOnlyDictionary<string, JsonElement>? Annotation
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FileFormat? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Csv.ValueEquals(other.Csv)
            && Parquet.ValueEquals(other.Parquet)
            && Mp4.ValueEquals(other.Mp4)
            && Annotation.ValueEquals(other.Annotation)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Csv);
        hash.AddValue(Parquet);
        hash.AddValue(Mp4);
        hash.AddValue(Annotation);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
