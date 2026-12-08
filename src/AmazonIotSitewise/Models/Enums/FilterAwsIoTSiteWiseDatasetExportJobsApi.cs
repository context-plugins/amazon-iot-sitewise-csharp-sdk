using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Enum;

namespace AmazonIotSitewise.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<FilterAwsIoTSiteWiseDatasetExportJobsApi>))]
public sealed class FilterAwsIoTSiteWiseDatasetExportJobsApi : OpenStringEnum<FilterAwsIoTSiteWiseDatasetExportJobsApi>
{
    private FilterAwsIoTSiteWiseDatasetExportJobsApi(string value) : base(value)
    {
    }

    public static readonly FilterAwsIoTSiteWiseDatasetExportJobsApi All = new("ALL");

    public static readonly FilterAwsIoTSiteWiseDatasetExportJobsApi Submitted = new("SUBMITTED");

    public static readonly FilterAwsIoTSiteWiseDatasetExportJobsApi Running = new("RUNNING");

    public static readonly FilterAwsIoTSiteWiseDatasetExportJobsApi Completed = new("COMPLETED");

    public static readonly FilterAwsIoTSiteWiseDatasetExportJobsApi CompletedWithErrors = new("COMPLETED_WITH_ERRORS");

    public static readonly FilterAwsIoTSiteWiseDatasetExportJobsApi Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onAll,
        Func<TResult> onSubmitted,
        Func<TResult> onRunning,
        Func<TResult> onCompleted,
        Func<TResult> onCompletedWithErrors,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == All => onAll(),
            _ when this == Submitted => onSubmitted(),
            _ when this == Running => onRunning(),
            _ when this == Completed => onCompleted(),
            _ when this == CompletedWithErrors => onCompletedWithErrors(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onAll,
        Action onSubmitted,
        Action onRunning,
        Action onCompleted,
        Action onCompletedWithErrors,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == All) onAll();
        else if (this == Submitted) onSubmitted();
        else if (this == Running) onRunning();
        else if (this == Completed) onCompleted();
        else if (this == CompletedWithErrors) onCompletedWithErrors();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
