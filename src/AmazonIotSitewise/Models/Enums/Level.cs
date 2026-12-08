using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Enum;

namespace AmazonIotSitewise.Models.Enums;

/// <summary>
/// The IoT SiteWise logging verbosity level.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Level>))]
public sealed class Level : OpenStringEnum<Level>
{
    private Level(string value) : base(value)
    {
    }

    public static readonly Level Error = new("ERROR");

    public static readonly Level Info = new("INFO");

    public static readonly Level Off = new("OFF");

    public TResult Match<TResult>(Func<TResult> onError,
        Func<TResult> onInfo,
        Func<TResult> onOff,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Error => onError(),
            _ when this == Info => onInfo(),
            _ when this == Off => onOff(),
            _ => otherwise(Value)
        };

    public void Match(Action onError, Action onInfo, Action onOff, Action<string> otherwise)
    {
        if (this == Error) onError();
        else if (this == Info) onInfo();
        else if (this == Off) onOff();
        else otherwise(Value);
    }
}
