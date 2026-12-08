using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Enum;

namespace AmazonIotSitewise.Models.Enums;

/// <summary>
/// The status of the enrichment job after cancellation. This will be CANCELLED, indicating the job was successfully cancelled or was already in CANCELLED state (idempotent behavior).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAwsIoTSiteWiseCancelApi>))]
public sealed class StatusAwsIoTSiteWiseCancelApi : OpenStringEnum<StatusAwsIoTSiteWiseCancelApi>
{
    private StatusAwsIoTSiteWiseCancelApi(string value) : base(value)
    {
    }

    public static readonly StatusAwsIoTSiteWiseCancelApi Pending = new("PENDING");

    public static readonly StatusAwsIoTSiteWiseCancelApi Running = new("RUNNING");

    public static readonly StatusAwsIoTSiteWiseCancelApi Completed = new("COMPLETED");

    public static readonly StatusAwsIoTSiteWiseCancelApi Failed = new("FAILED");

    public static readonly StatusAwsIoTSiteWiseCancelApi TimedOut = new("TIMED_OUT");

    public static readonly StatusAwsIoTSiteWiseCancelApi Cancelled = new("CANCELLED");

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
