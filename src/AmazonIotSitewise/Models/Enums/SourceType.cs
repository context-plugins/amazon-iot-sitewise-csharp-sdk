using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Enum;

namespace AmazonIotSitewise.Models.Enums;

/// <summary>
/// The type of data source for the dataset.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SourceType>))]
public sealed class SourceType : OpenStringEnum<SourceType>
{
    private SourceType(string value) : base(value)
    {
    }

    public static readonly SourceType Kendra = new("KENDRA");

    public static readonly SourceType Sitewise = new("SITEWISE");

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
