using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Extensions;
using AmazonIotSitewise.Core.Models;
using AmazonIotSitewise.Models.Enums;

namespace AmazonIotSitewise.Models;

public record DatasetItem
{
    /// <summary>
    /// The unique identifier for the dataset.
    /// </summary>
    [JsonPropertyName("datasetId")]
    public required string DatasetId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("trimSettings")]
    public TrimSettings? TrimSettings { get; init; }

    /// <summary>
    /// The optional subset of data types to export. If omitted, all data types are exported.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("exportDataTypes")]
    public IReadOnlyList<ExportDataType>? ExportDataTypes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DatasetItem? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DatasetId.ValueEquals(other.DatasetId)
            && TrimSettings.ValueEquals(other.TrimSettings)
            && ExportDataTypes.ValueEquals(other.ExportDataTypes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DatasetId);
        hash.AddValue(TrimSettings);
        hash.AddValue(ExportDataTypes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
