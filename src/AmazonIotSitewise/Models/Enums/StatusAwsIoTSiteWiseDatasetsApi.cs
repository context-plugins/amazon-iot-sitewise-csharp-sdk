using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Enum;

namespace AmazonIotSitewise.Models.Enums;

/// <summary>
/// The enrichment status of the data type in the dataset.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAwsIoTSiteWiseDatasetsApi>))]
public sealed class StatusAwsIoTSiteWiseDatasetsApi : OpenStringEnum<StatusAwsIoTSiteWiseDatasetsApi>
{
    private StatusAwsIoTSiteWiseDatasetsApi(string value) : base(value)
    {
    }

    public static readonly StatusAwsIoTSiteWiseDatasetsApi FullyEnriched = new("FULLY_ENRICHED");

    public static readonly StatusAwsIoTSiteWiseDatasetsApi PartiallyEnriched = new("PARTIALLY_ENRICHED");

    public static readonly StatusAwsIoTSiteWiseDatasetsApi NotEnriched = new("NOT_ENRICHED");

    public TResult Match<TResult>(Func<TResult> onFullyEnriched,
        Func<TResult> onPartiallyEnriched,
        Func<TResult> onNotEnriched,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FullyEnriched => onFullyEnriched(),
            _ when this == PartiallyEnriched => onPartiallyEnriched(),
            _ when this == NotEnriched => onNotEnriched(),
            _ => otherwise(Value)
        };

    public void Match(Action onFullyEnriched,
        Action onPartiallyEnriched,
        Action onNotEnriched,
        Action<string> otherwise)
    {
        if (this == FullyEnriched) onFullyEnriched();
        else if (this == PartiallyEnriched) onPartiallyEnriched();
        else if (this == NotEnriched) onNotEnriched();
        else otherwise(Value);
    }
}
