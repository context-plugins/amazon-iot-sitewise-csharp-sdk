using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Enum;

namespace AmazonIotSitewise.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AggregateType>))]
public sealed class AggregateType : OpenStringEnum<AggregateType>
{
    private AggregateType(string value) : base(value)
    {
    }

    public static readonly AggregateType Average = new("AVERAGE");

    public static readonly AggregateType Count = new("COUNT");

    public static readonly AggregateType Maximum = new("MAXIMUM");

    public static readonly AggregateType Minimum = new("MINIMUM");

    public static readonly AggregateType Sum = new("SUM");

    public static readonly AggregateType StandardDeviation = new("STANDARD_DEVIATION");

    public TResult Match<TResult>(Func<TResult> onAverage,
        Func<TResult> onCount,
        Func<TResult> onMaximum,
        Func<TResult> onMinimum,
        Func<TResult> onSum,
        Func<TResult> onStandardDeviation,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Average => onAverage(),
            _ when this == Count => onCount(),
            _ when this == Maximum => onMaximum(),
            _ when this == Minimum => onMinimum(),
            _ when this == Sum => onSum(),
            _ when this == StandardDeviation => onStandardDeviation(),
            _ => otherwise(Value)
        };

    public void Match(Action onAverage,
        Action onCount,
        Action onMaximum,
        Action onMinimum,
        Action onSum,
        Action onStandardDeviation,
        Action<string> otherwise)
    {
        if (this == Average) onAverage();
        else if (this == Count) onCount();
        else if (this == Maximum) onMaximum();
        else if (this == Minimum) onMinimum();
        else if (this == Sum) onSum();
        else if (this == StandardDeviation) onStandardDeviation();
        else otherwise(Value);
    }
}
