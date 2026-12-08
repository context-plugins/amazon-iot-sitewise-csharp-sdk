using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Enum;

namespace AmazonIotSitewise.Models.Enums;

/// <summary>
/// Current status of the enrichment job. Possible values: PENDING: Job is waiting to start processing RUNNING: Job is actively processing video data COMPLETED: Job finished successfully; embeddings available in IoT SiteWise FAILED: Job encountered an error; see failureMessage for details TIMED_OUT: Job exceeded maximum processing time limit CANCELLED: Job was cancelled by user request
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusDescribeEnrichmentJobResponse>))]
public sealed class StatusDescribeEnrichmentJobResponse : OpenStringEnum<StatusDescribeEnrichmentJobResponse>
{
    private StatusDescribeEnrichmentJobResponse(string value) : base(value)
    {
    }

    public static readonly StatusDescribeEnrichmentJobResponse Pending = new("PENDING");

    public static readonly StatusDescribeEnrichmentJobResponse Running = new("RUNNING");

    public static readonly StatusDescribeEnrichmentJobResponse Completed = new("COMPLETED");

    public static readonly StatusDescribeEnrichmentJobResponse Failed = new("FAILED");

    public static readonly StatusDescribeEnrichmentJobResponse TimedOut = new("TIMED_OUT");

    public static readonly StatusDescribeEnrichmentJobResponse Cancelled = new("CANCELLED");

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
