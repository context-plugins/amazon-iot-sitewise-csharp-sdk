using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Enum;

namespace AmazonIotSitewise.Models.Enums;

/// <summary>
/// Initial status of the enrichment job, typically PENDING. The job will transition to RUNNING when processing begins, then to a terminal state (COMPLETED, FAILED, TIMED_OUT, or CANCELLED). Use DescribeEnrichmentJob to track status changes.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAwsIoTSiteWiseEnrichmentJobsApi>))]
public sealed class StatusAwsIoTSiteWiseEnrichmentJobsApi : OpenStringEnum<StatusAwsIoTSiteWiseEnrichmentJobsApi>
{
    private StatusAwsIoTSiteWiseEnrichmentJobsApi(string value) : base(value)
    {
    }

    public static readonly StatusAwsIoTSiteWiseEnrichmentJobsApi Pending = new("PENDING");

    public static readonly StatusAwsIoTSiteWiseEnrichmentJobsApi Running = new("RUNNING");

    public static readonly StatusAwsIoTSiteWiseEnrichmentJobsApi Completed = new("COMPLETED");

    public static readonly StatusAwsIoTSiteWiseEnrichmentJobsApi Failed = new("FAILED");

    public static readonly StatusAwsIoTSiteWiseEnrichmentJobsApi TimedOut = new("TIMED_OUT");

    public static readonly StatusAwsIoTSiteWiseEnrichmentJobsApi Cancelled = new("CANCELLED");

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
