using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Enum;

namespace AmazonIotSitewise.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<QualityVariantCccbdl>))]
public sealed class QualityVariantCccbdl : OpenStringEnum<QualityVariantCccbdl>
{
    private QualityVariantCccbdl(string value) : base(value)
    {
    }

    public static readonly QualityVariantCccbdl Good = new("GOOD");

    public static readonly QualityVariantCccbdl Bad = new("BAD");

    public static readonly QualityVariantCccbdl Uncertain = new("UNCERTAIN");

    public TResult Match<TResult>(Func<TResult> onGood,
        Func<TResult> onBad,
        Func<TResult> onUncertain,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Good => onGood(),
            _ when this == Bad => onBad(),
            _ when this == Uncertain => onUncertain(),
            _ => otherwise(Value)
        };

    public void Match(Action onGood, Action onBad, Action onUncertain, Action<string> otherwise)
    {
        if (this == Good) onGood();
        else if (this == Bad) onBad();
        else if (this == Uncertain) onUncertain();
        else otherwise(Value);
    }
}
