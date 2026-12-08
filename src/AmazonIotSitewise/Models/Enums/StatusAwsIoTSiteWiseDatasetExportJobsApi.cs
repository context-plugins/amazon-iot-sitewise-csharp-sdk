using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Enum;

namespace AmazonIotSitewise.Models.Enums;

/// <summary>
/// The current status of the dataset export job.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAwsIoTSiteWiseDatasetExportJobsApi>))]
public sealed class StatusAwsIoTSiteWiseDatasetExportJobsApi : OpenStringEnum<StatusAwsIoTSiteWiseDatasetExportJobsApi>
{
    private StatusAwsIoTSiteWiseDatasetExportJobsApi(string value) : base(value)
    {
    }

    public static readonly StatusAwsIoTSiteWiseDatasetExportJobsApi Submitted = new("SUBMITTED");

    public static readonly StatusAwsIoTSiteWiseDatasetExportJobsApi Running = new("RUNNING");

    public static readonly StatusAwsIoTSiteWiseDatasetExportJobsApi Completed = new("COMPLETED");

    public static readonly StatusAwsIoTSiteWiseDatasetExportJobsApi CompletedWithErrors = new("COMPLETED_WITH_ERRORS");

    public static readonly StatusAwsIoTSiteWiseDatasetExportJobsApi Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onSubmitted,
        Func<TResult> onRunning,
        Func<TResult> onCompleted,
        Func<TResult> onCompletedWithErrors,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Submitted => onSubmitted(),
            _ when this == Running => onRunning(),
            _ when this == Completed => onCompleted(),
            _ when this == CompletedWithErrors => onCompletedWithErrors(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onSubmitted,
        Action onRunning,
        Action onCompleted,
        Action onCompletedWithErrors,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == Submitted) onSubmitted();
        else if (this == Running) onRunning();
        else if (this == Completed) onCompleted();
        else if (this == CompletedWithErrors) onCompletedWithErrors();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
