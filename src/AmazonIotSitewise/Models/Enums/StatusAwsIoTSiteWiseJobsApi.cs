using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Enum;

namespace AmazonIotSitewise.Models.Enums;

/// <summary>
/// The status of the bulk import job can be one of following values: PENDING – IoT SiteWise is waiting for the current bulk import job to finish. CANCELLED – The bulk import job has been canceled. RUNNING – IoT SiteWise is processing your request to import your data from Amazon S3. COMPLETED – IoT SiteWise successfully completed your request to import data from Amazon S3. FAILED – IoT SiteWise couldn't process your request to import data from Amazon S3. You can use logs saved in the specified error report location in Amazon S3 to troubleshoot issues. COMPLETED_WITH_FAILURES – IoT SiteWise complet
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAwsIoTSiteWiseJobsApi>))]
public sealed class StatusAwsIoTSiteWiseJobsApi : OpenStringEnum<StatusAwsIoTSiteWiseJobsApi>
{
    private StatusAwsIoTSiteWiseJobsApi(string value) : base(value)
    {
    }

    public static readonly StatusAwsIoTSiteWiseJobsApi Pending = new("PENDING");

    public static readonly StatusAwsIoTSiteWiseJobsApi Cancelled = new("CANCELLED");

    public static readonly StatusAwsIoTSiteWiseJobsApi Running = new("RUNNING");

    public static readonly StatusAwsIoTSiteWiseJobsApi Completed = new("COMPLETED");

    public static readonly StatusAwsIoTSiteWiseJobsApi Failed = new("FAILED");

    public static readonly StatusAwsIoTSiteWiseJobsApi CompletedWithFailures = new("COMPLETED_WITH_FAILURES");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onCancelled,
        Func<TResult> onRunning,
        Func<TResult> onCompleted,
        Func<TResult> onFailed,
        Func<TResult> onCompletedWithFailures,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == Cancelled => onCancelled(),
            _ when this == Running => onRunning(),
            _ when this == Completed => onCompleted(),
            _ when this == Failed => onFailed(),
            _ when this == CompletedWithFailures => onCompletedWithFailures(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending,
        Action onCancelled,
        Action onRunning,
        Action onCompleted,
        Action onFailed,
        Action onCompletedWithFailures,
        Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == Cancelled) onCancelled();
        else if (this == Running) onRunning();
        else if (this == Completed) onCompleted();
        else if (this == Failed) onFailed();
        else if (this == CompletedWithFailures) onCompletedWithFailures();
        else otherwise(Value);
    }
}
