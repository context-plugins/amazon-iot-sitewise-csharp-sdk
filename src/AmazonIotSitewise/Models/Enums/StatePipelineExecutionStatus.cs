using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Enum;

namespace AmazonIotSitewise.Models.Enums;

/// <summary>
/// Current state of the pipeline execution.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatePipelineExecutionStatus>))]
public sealed class StatePipelineExecutionStatus : OpenStringEnum<StatePipelineExecutionStatus>
{
    private StatePipelineExecutionStatus(string value) : base(value)
    {
    }

    public static readonly StatePipelineExecutionStatus NotStarted = new("NOT_STARTED");

    public static readonly StatePipelineExecutionStatus Running = new("RUNNING");

    public static readonly StatePipelineExecutionStatus Succeeded = new("SUCCEEDED");

    public static readonly StatePipelineExecutionStatus Failed = new("FAILED");

    public static readonly StatePipelineExecutionStatus Cancelling = new("CANCELLING");

    public static readonly StatePipelineExecutionStatus Cancelled = new("CANCELLED");

    public TResult Match<TResult>(Func<TResult> onNotStarted,
        Func<TResult> onRunning,
        Func<TResult> onSucceeded,
        Func<TResult> onFailed,
        Func<TResult> onCancelling,
        Func<TResult> onCancelled,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == NotStarted => onNotStarted(),
            _ when this == Running => onRunning(),
            _ when this == Succeeded => onSucceeded(),
            _ when this == Failed => onFailed(),
            _ when this == Cancelling => onCancelling(),
            _ when this == Cancelled => onCancelled(),
            _ => otherwise(Value)
        };

    public void Match(Action onNotStarted,
        Action onRunning,
        Action onSucceeded,
        Action onFailed,
        Action onCancelling,
        Action onCancelled,
        Action<string> otherwise)
    {
        if (this == NotStarted) onNotStarted();
        else if (this == Running) onRunning();
        else if (this == Succeeded) onSucceeded();
        else if (this == Failed) onFailed();
        else if (this == Cancelling) onCancelling();
        else if (this == Cancelled) onCancelled();
        else otherwise(Value);
    }
}
