using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Enum;

namespace AmazonIotSitewise.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<MatchForVersionType>))]
public sealed class MatchForVersionType : OpenStringEnum<MatchForVersionType>
{
    private MatchForVersionType(string value) : base(value)
    {
    }

    public static readonly MatchForVersionType Latest = new("LATEST");

    public static readonly MatchForVersionType Active = new("ACTIVE");

    public TResult Match<TResult>(Func<TResult> onLatest, Func<TResult> onActive, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Latest => onLatest(),
            _ when this == Active => onActive(),
            _ => otherwise(Value)
        };

    public void Match(Action onLatest, Action onActive, Action<string> otherwise)
    {
        if (this == Latest) onLatest();
        else if (this == Active) onActive();
        else otherwise(Value);
    }
}
