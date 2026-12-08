using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Extensions;
using AmazonIotSitewise.Core.Models;
using AmazonIotSitewise.Models.Enums;

namespace AmazonIotSitewise.Models;

public record BatchGetAssetPropertyAggregatesEntry
{
    /// <summary>
    /// The ID of the entry.
    /// </summary>
    [JsonPropertyName("entryId")]
    public required string EntryId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the asset in which the asset property was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("assetId")]
    public string? AssetId { get; init; }

    /// <summary>
    /// The ID of the asset property, in UUID format.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("propertyId")]
    public string? PropertyId { get; init; }

    /// <summary>
    /// The alias that identifies the property, such as an OPC-UA server data stream path (for example, /company/windfarm/3/turbine/7/temperature). For more information, see Mapping industrial data streams to asset properties in the IoT SiteWise User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("propertyAlias")]
    public string? PropertyAlias { get; init; }

    /// <summary>
    /// The data aggregating function.
    /// </summary>
    [JsonPropertyName("aggregateTypes")]
    public required IReadOnlyList<AggregateType> AggregateTypes
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The time interval over which to aggregate data.
    /// </summary>
    [JsonPropertyName("resolution")]
    public required string Resolution
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The exclusive start of the range from which to query historical data, expressed in seconds in Unix epoch time.
    /// </summary>
    [JsonPropertyName("startDate")]
    public required DateTimeOffset StartDate { get; init; }

    /// <summary>
    /// The inclusive end of the range from which to query historical data, expressed in seconds in Unix epoch time.
    /// </summary>
    [JsonPropertyName("endDate")]
    public required DateTimeOffset EndDate { get; init; }

    /// <summary>
    /// The quality by which to filter asset data.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("qualities")]
    public IReadOnlyList<QualityVariantCccbdl>? Qualities { get; init; }

    /// <summary>
    /// The chronological sorting order of the requested information. Default: ASCENDING
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timeOrdering")]
    public TimeOrdering? TimeOrdering { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BatchGetAssetPropertyAggregatesEntry? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EntryId.ValueEquals(other.EntryId)
            && AssetId.ValueEquals(other.AssetId)
            && PropertyId.ValueEquals(other.PropertyId)
            && PropertyAlias.ValueEquals(other.PropertyAlias)
            && AggregateTypes.ValueEquals(other.AggregateTypes)
            && Resolution.ValueEquals(other.Resolution)
            && StartDate.ValueEquals(other.StartDate)
            && EndDate.ValueEquals(other.EndDate)
            && Qualities.ValueEquals(other.Qualities)
            && TimeOrdering.ValueEquals(other.TimeOrdering)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EntryId);
        hash.AddValue(AssetId);
        hash.AddValue(PropertyId);
        hash.AddValue(PropertyAlias);
        hash.AddValue(AggregateTypes);
        hash.AddValue(Resolution);
        hash.AddValue(StartDate);
        hash.AddValue(EndDate);
        hash.AddValue(Qualities);
        hash.AddValue(TimeOrdering);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
