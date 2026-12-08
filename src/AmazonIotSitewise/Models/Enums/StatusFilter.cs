using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Enum;

namespace AmazonIotSitewise.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusFilter>))]
public sealed class StatusFilter : OpenStringEnum<StatusFilter>
{
    private StatusFilter(string value) : base(value)
    {
    }

    public static readonly StatusFilter Queued = new("QUEUED");

    public static readonly StatusFilter Running = new("RUNNING");

    public static readonly StatusFilter Succeeded = new("SUCCEEDED");

    public static readonly StatusFilter Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onQueued,
        Func<TResult> onRunning,
        Func<TResult> onSucceeded,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Queued => onQueued(),
            _ when this == Running => onRunning(),
            _ when this == Succeeded => onSucceeded(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onQueued, Action onRunning, Action onSucceeded, Action onFailed, Action<string> otherwise)
    {
        if (this == Queued) onQueued();
        else if (this == Running) onRunning();
        else if (this == Succeeded) onSucceeded();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
