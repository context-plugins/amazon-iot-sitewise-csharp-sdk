using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Enum;

namespace AmazonIotSitewise.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<FilterAwsIoTSiteWiseJobsApi>))]
public sealed class FilterAwsIoTSiteWiseJobsApi : OpenStringEnum<FilterAwsIoTSiteWiseJobsApi>
{
    private FilterAwsIoTSiteWiseJobsApi(string value) : base(value)
    {
    }

    public static readonly FilterAwsIoTSiteWiseJobsApi All = new("ALL");

    public static readonly FilterAwsIoTSiteWiseJobsApi Pending = new("PENDING");

    public static readonly FilterAwsIoTSiteWiseJobsApi Running = new("RUNNING");

    public static readonly FilterAwsIoTSiteWiseJobsApi Cancelled = new("CANCELLED");

    public static readonly FilterAwsIoTSiteWiseJobsApi Failed = new("FAILED");

    public static readonly FilterAwsIoTSiteWiseJobsApi CompletedWithFailures = new("COMPLETED_WITH_FAILURES");

    public static readonly FilterAwsIoTSiteWiseJobsApi Completed = new("COMPLETED");

    public TResult Match<TResult>(Func<TResult> onAll,
        Func<TResult> onPending,
        Func<TResult> onRunning,
        Func<TResult> onCancelled,
        Func<TResult> onFailed,
        Func<TResult> onCompletedWithFailures,
        Func<TResult> onCompleted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == All => onAll(),
            _ when this == Pending => onPending(),
            _ when this == Running => onRunning(),
            _ when this == Cancelled => onCancelled(),
            _ when this == Failed => onFailed(),
            _ when this == CompletedWithFailures => onCompletedWithFailures(),
            _ when this == Completed => onCompleted(),
            _ => otherwise(Value)
        };

    public void Match(Action onAll,
        Action onPending,
        Action onRunning,
        Action onCancelled,
        Action onFailed,
        Action onCompletedWithFailures,
        Action onCompleted,
        Action<string> otherwise)
    {
        if (this == All) onAll();
        else if (this == Pending) onPending();
        else if (this == Running) onRunning();
        else if (this == Cancelled) onCancelled();
        else if (this == Failed) onFailed();
        else if (this == CompletedWithFailures) onCompletedWithFailures();
        else if (this == Completed) onCompleted();
        else otherwise(Value);
    }
}
