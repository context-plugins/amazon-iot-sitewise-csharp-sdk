using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Enum;

namespace AmazonIotSitewise.Models.Enums;

/// <summary>
/// Current status of the job: PENDING, RUNNING, COMPLETED, FAILED, TIMED_OUT, or CANCELLED. Use this to quickly identify active jobs or jobs requiring attention.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusEnrichmentJobSummary>))]
public sealed class StatusEnrichmentJobSummary : OpenStringEnum<StatusEnrichmentJobSummary>
{
    private StatusEnrichmentJobSummary(string value) : base(value)
    {
    }

    public static readonly StatusEnrichmentJobSummary Pending = new("PENDING");

    public static readonly StatusEnrichmentJobSummary Running = new("RUNNING");

    public static readonly StatusEnrichmentJobSummary Completed = new("COMPLETED");

    public static readonly StatusEnrichmentJobSummary Failed = new("FAILED");

    public static readonly StatusEnrichmentJobSummary TimedOut = new("TIMED_OUT");

    public static readonly StatusEnrichmentJobSummary Cancelled = new("CANCELLED");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onRunning,
        Func<TResult> onCompleted,
        Func<TResult> onFailed,
        Func<TResult> onTimedOut,
        Func<TResult> onCancelled,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == Running => onRunning(),
            _ when this == Completed => onCompleted(),
            _ when this == Failed => onFailed(),
            _ when this == TimedOut => onTimedOut(),
            _ when this == Cancelled => onCancelled(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending,
        Action onRunning,
        Action onCompleted,
        Action onFailed,
        Action onTimedOut,
        Action onCancelled,
        Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == Running) onRunning();
        else if (this == Completed) onCompleted();
        else if (this == Failed) onFailed();
        else if (this == TimedOut) onTimedOut();
        else if (this == Cancelled) onCancelled();
        else otherwise(Value);
    }
}
