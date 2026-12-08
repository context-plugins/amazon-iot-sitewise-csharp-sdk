using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Enum;

namespace AmazonIotSitewise.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TimeSeriesType>))]
public sealed class TimeSeriesType : OpenStringEnum<TimeSeriesType>
{
    private TimeSeriesType(string value) : base(value)
    {
    }

    public static readonly TimeSeriesType Associated = new("ASSOCIATED");

    public static readonly TimeSeriesType Disassociated = new("DISASSOCIATED");

    public TResult Match<TResult>(Func<TResult> onAssociated,
        Func<TResult> onDisassociated,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Associated => onAssociated(),
            _ when this == Disassociated => onDisassociated(),
            _ => otherwise(Value)
        };

    public void Match(Action onAssociated, Action onDisassociated, Action<string> otherwise)
    {
        if (this == Associated) onAssociated();
        else if (this == Disassociated) onDisassociated();
        else otherwise(Value);
    }
}
