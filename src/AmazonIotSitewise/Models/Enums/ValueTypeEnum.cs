using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Enum;

namespace AmazonIotSitewise.Models.Enums;

/// <summary>
/// The type of null asset property data.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ValueTypeEnum>))]
public sealed class ValueTypeEnum : OpenStringEnum<ValueTypeEnum>
{
    private ValueTypeEnum(string value) : base(value)
    {
    }

    public static readonly ValueTypeEnum D = new("D");

    public static readonly ValueTypeEnum B = new("B");

    public static readonly ValueTypeEnum S = new("S");

    public static readonly ValueTypeEnum I = new("I");

    public static readonly ValueTypeEnum U = new("U");

    public TResult Match<TResult>(Func<TResult> onD,
        Func<TResult> onB,
        Func<TResult> onS,
        Func<TResult> onI,
        Func<TResult> onU,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == D => onD(),
            _ when this == B => onB(),
            _ when this == S => onS(),
            _ when this == I => onI(),
            _ when this == U => onU(),
            _ => otherwise(Value)
        };

    public void Match(Action onD, Action onB, Action onS, Action onI, Action onU, Action<string> otherwise)
    {
        if (this == D) onD();
        else if (this == B) onB();
        else if (this == S) onS();
        else if (this == I) onI();
        else if (this == U) onU();
        else otherwise(Value);
    }
}
