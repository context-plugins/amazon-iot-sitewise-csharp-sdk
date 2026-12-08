using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Enum;

namespace AmazonIotSitewise.Models.Enums;

/// <summary>
/// The current state of the computation model.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateExecutionStatus>))]
public sealed class StateExecutionStatus : OpenStringEnum<StateExecutionStatus>
{
    private StateExecutionStatus(string value) : base(value)
    {
    }

    public static readonly StateExecutionStatus Running = new("RUNNING");

    public static readonly StateExecutionStatus Completed = new("COMPLETED");

    public static readonly StateExecutionStatus Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onRunning,
        Func<TResult> onCompleted,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Running => onRunning(),
            _ when this == Completed => onCompleted(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onRunning, Action onCompleted, Action onFailed, Action<string> otherwise)
    {
        if (this == Running) onRunning();
        else if (this == Completed) onCompleted();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
