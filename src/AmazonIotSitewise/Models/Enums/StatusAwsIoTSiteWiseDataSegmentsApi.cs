using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Enum;

namespace AmazonIotSitewise.Models.Enums;

/// <summary>
/// The enrichment status of the data segment.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAwsIoTSiteWiseDataSegmentsApi>))]
public sealed class StatusAwsIoTSiteWiseDataSegmentsApi : OpenStringEnum<StatusAwsIoTSiteWiseDataSegmentsApi>
{
    private StatusAwsIoTSiteWiseDataSegmentsApi(string value) : base(value)
    {
    }

    public static readonly StatusAwsIoTSiteWiseDataSegmentsApi Enriched = new("ENRICHED");

    public static readonly StatusAwsIoTSiteWiseDataSegmentsApi NotEnriched = new("NOT_ENRICHED");

    public TResult Match<TResult>(Func<TResult> onEnriched,
        Func<TResult> onNotEnriched,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enriched => onEnriched(),
            _ when this == NotEnriched => onNotEnriched(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnriched, Action onNotEnriched, Action<string> otherwise)
    {
        if (this == Enriched) onEnriched();
        else if (this == NotEnriched) onNotEnriched();
        else otherwise(Value);
    }
}
