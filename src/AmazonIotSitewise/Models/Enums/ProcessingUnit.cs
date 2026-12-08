using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Enum;

namespace AmazonIotSitewise.Models.Enums;

/// <summary>
/// The processing unit allocation that determines the vCPU, memory, and GPU resources.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ProcessingUnit>))]
public sealed class ProcessingUnit : OpenStringEnum<ProcessingUnit>
{
    private ProcessingUnit(string value) : base(value)
    {
    }

    public static readonly ProcessingUnit Units2 = new("UNITS_2");

    public static readonly ProcessingUnit Units4 = new("UNITS_4");

    public static readonly ProcessingUnit Units8 = new("UNITS_8");

    public static readonly ProcessingUnit Units12 = new("UNITS_12");

    public static readonly ProcessingUnit Units16 = new("UNITS_16");

    public static readonly ProcessingUnit Units24 = new("UNITS_24");

    public static readonly ProcessingUnit Units32 = new("UNITS_32");

    public static readonly ProcessingUnit Units36 = new("UNITS_36");

    public static readonly ProcessingUnit Units48 = new("UNITS_48");

    public static readonly ProcessingUnit Units60 = new("UNITS_60");

    public static readonly ProcessingUnit Units64 = new("UNITS_64");

    public static readonly ProcessingUnit Units72 = new("UNITS_72");

    public static readonly ProcessingUnit Units84 = new("UNITS_84");

    public static readonly ProcessingUnit Units96 = new("UNITS_96");

    public TResult Match<TResult>(Func<TResult> onUnits2,
        Func<TResult> onUnits4,
        Func<TResult> onUnits8,
        Func<TResult> onUnits12,
        Func<TResult> onUnits16,
        Func<TResult> onUnits24,
        Func<TResult> onUnits32,
        Func<TResult> onUnits36,
        Func<TResult> onUnits48,
        Func<TResult> onUnits60,
        Func<TResult> onUnits64,
        Func<TResult> onUnits72,
        Func<TResult> onUnits84,
        Func<TResult> onUnits96,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Units2 => onUnits2(),
            _ when this == Units4 => onUnits4(),
            _ when this == Units8 => onUnits8(),
            _ when this == Units12 => onUnits12(),
            _ when this == Units16 => onUnits16(),
            _ when this == Units24 => onUnits24(),
            _ when this == Units32 => onUnits32(),
            _ when this == Units36 => onUnits36(),
            _ when this == Units48 => onUnits48(),
            _ when this == Units60 => onUnits60(),
            _ when this == Units64 => onUnits64(),
            _ when this == Units72 => onUnits72(),
            _ when this == Units84 => onUnits84(),
            _ when this == Units96 => onUnits96(),
            _ => otherwise(Value)
        };

    public void Match(Action onUnits2,
        Action onUnits4,
        Action onUnits8,
        Action onUnits12,
        Action onUnits16,
        Action onUnits24,
        Action onUnits32,
        Action onUnits36,
        Action onUnits48,
        Action onUnits60,
        Action onUnits64,
        Action onUnits72,
        Action onUnits84,
        Action onUnits96,
        Action<string> otherwise)
    {
        if (this == Units2) onUnits2();
        else if (this == Units4) onUnits4();
        else if (this == Units8) onUnits8();
        else if (this == Units12) onUnits12();
        else if (this == Units16) onUnits16();
        else if (this == Units24) onUnits24();
        else if (this == Units32) onUnits32();
        else if (this == Units36) onUnits36();
        else if (this == Units48) onUnits48();
        else if (this == Units60) onUnits60();
        else if (this == Units64) onUnits64();
        else if (this == Units72) onUnits72();
        else if (this == Units84) onUnits84();
        else if (this == Units96) onUnits96();
        else otherwise(Value);
    }
}
