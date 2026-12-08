using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Enum;

namespace AmazonIotSitewise.Models.Enums;

/// <summary>
/// The current notification state.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatePropertyNotification>))]
public sealed class StatePropertyNotification : OpenStringEnum<StatePropertyNotification>
{
    private StatePropertyNotification(string value) : base(value)
    {
    }

    public static readonly StatePropertyNotification Enabled = new("ENABLED");

    public static readonly StatePropertyNotification Disabled = new("DISABLED");

    public TResult Match<TResult>(Func<TResult> onEnabled, Func<TResult> onDisabled, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabled => onEnabled(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabled, Action onDisabled, Action<string> otherwise)
    {
        if (this == Enabled) onEnabled();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}
