using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Enum;

namespace AmazonIotSitewise.Models.Enums;

/// <summary>
/// The data source type of the dataset.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SourceTypeDatasetSummary>))]
public sealed class SourceTypeDatasetSummary : OpenStringEnum<SourceTypeDatasetSummary>
{
    private SourceTypeDatasetSummary(string value) : base(value)
    {
    }

    public static readonly SourceTypeDatasetSummary Kendra = new("KENDRA");

    public static readonly SourceTypeDatasetSummary Sitewise = new("SITEWISE");

    public TResult Match<TResult>(Func<TResult> onKendra, Func<TResult> onSitewise, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Kendra => onKendra(),
            _ when this == Sitewise => onSitewise(),
            _ => otherwise(Value)
        };

    public void Match(Action onKendra, Action onSitewise, Action<string> otherwise)
    {
        if (this == Kendra) onKendra();
        else if (this == Sitewise) onSitewise();
        else otherwise(Value);
    }
}
