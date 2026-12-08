using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Enum;

namespace AmazonIotSitewise.Models.Enums;

/// <summary>
/// The current query status.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusCancelQueryResponse>))]
public sealed class StatusCancelQueryResponse : OpenStringEnum<StatusCancelQueryResponse>
{
    private StatusCancelQueryResponse(string value) : base(value)
    {
    }

    public static readonly StatusCancelQueryResponse Submitted = new("SUBMITTED");

    public static readonly StatusCancelQueryResponse Running = new("RUNNING");

    public static readonly StatusCancelQueryResponse Completed = new("COMPLETED");

    public static readonly StatusCancelQueryResponse Failed = new("FAILED");

    public static readonly StatusCancelQueryResponse Canceled = new("CANCELED");

    public static readonly StatusCancelQueryResponse Canceling = new("CANCELING");

    public TResult Match<TResult>(Func<TResult> onSubmitted,
        Func<TResult> onRunning,
        Func<TResult> onCompleted,
        Func<TResult> onFailed,
        Func<TResult> onCanceled,
        Func<TResult> onCanceling,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Submitted => onSubmitted(),
            _ when this == Running => onRunning(),
            _ when this == Completed => onCompleted(),
            _ when this == Failed => onFailed(),
            _ when this == Canceled => onCanceled(),
            _ when this == Canceling => onCanceling(),
            _ => otherwise(Value)
        };

    public void Match(Action onSubmitted,
        Action onRunning,
        Action onCompleted,
        Action onFailed,
        Action onCanceled,
        Action onCanceling,
        Action<string> otherwise)
    {
        if (this == Submitted) onSubmitted();
        else if (this == Running) onRunning();
        else if (this == Completed) onCompleted();
        else if (this == Failed) onFailed();
        else if (this == Canceled) onCanceled();
        else if (this == Canceling) onCanceling();
        else otherwise(Value);
    }
}
