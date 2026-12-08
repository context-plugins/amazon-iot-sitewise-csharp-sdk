using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Enum;

namespace AmazonIotSitewise.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StateListPipelineExecutions>))]
public sealed class StateListPipelineExecutions : OpenStringEnum<StateListPipelineExecutions>
{
    private StateListPipelineExecutions(string value) : base(value)
    {
    }

    public static readonly StateListPipelineExecutions NotStarted = new("NOT_STARTED");

    public static readonly StateListPipelineExecutions Running = new("RUNNING");

    public static readonly StateListPipelineExecutions Succeeded = new("SUCCEEDED");

    public static readonly StateListPipelineExecutions Failed = new("FAILED");

    public static readonly StateListPipelineExecutions Cancelling = new("CANCELLING");

    public static readonly StateListPipelineExecutions Cancelled = new("CANCELLED");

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
