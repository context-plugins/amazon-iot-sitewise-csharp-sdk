using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Enum;

namespace AmazonIotSitewise.Models.Enums;

/// <summary>
/// The allowed data types that the column has as it's value.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ScalarType>))]
public sealed class ScalarType : OpenStringEnum<ScalarType>
{
    private ScalarType(string value) : base(value)
    {
    }

    public static readonly ScalarType Boolean = new("BOOLEAN");

    public static readonly ScalarType Int = new("INT");

    public static readonly ScalarType Double = new("DOUBLE");

    public static readonly ScalarType Timestamp = new("TIMESTAMP");

    public static readonly ScalarType String = new("STRING");

    public TResult Match<TResult>(Func<TResult> onBoolean,
        Func<TResult> onInt,
        Func<TResult> onDouble,
        Func<TResult> onTimestamp,
        Func<TResult> onString,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Boolean => onBoolean(),
            _ when this == Int => onInt(),
            _ when this == Double => onDouble(),
            _ when this == Timestamp => onTimestamp(),
            _ when this == String => onString(),
            _ => otherwise(Value)
        };

    public void Match(Action onBoolean,
        Action onInt,
        Action onDouble,
        Action onTimestamp,
        Action onString,
        Action<string> otherwise)
    {
        if (this == Boolean) onBoolean();
        else if (this == Int) onInt();
        else if (this == Double) onDouble();
        else if (this == Timestamp) onTimestamp();
        else if (this == String) onString();
        else otherwise(Value);
    }
}
