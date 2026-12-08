using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Enum;

namespace AmazonIotSitewise.Models.Enums;

/// <summary>
/// The current status of the search.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAwsIoTSiteWiseSearchesApi>))]
public sealed class StatusAwsIoTSiteWiseSearchesApi : OpenStringEnum<StatusAwsIoTSiteWiseSearchesApi>
{
    private StatusAwsIoTSiteWiseSearchesApi(string value) : base(value)
    {
    }

    public static readonly StatusAwsIoTSiteWiseSearchesApi Queued = new("QUEUED");

    public static readonly StatusAwsIoTSiteWiseSearchesApi Running = new("RUNNING");

    public static readonly StatusAwsIoTSiteWiseSearchesApi Succeeded = new("SUCCEEDED");

    public static readonly StatusAwsIoTSiteWiseSearchesApi Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onQueued,
        Func<TResult> onRunning,
        Func<TResult> onSucceeded,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Queued => onQueued(),
            _ when this == Running => onRunning(),
            _ when this == Succeeded => onSucceeded(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onQueued, Action onRunning, Action onSucceeded, Action onFailed, Action<string> otherwise)
    {
        if (this == Queued) onQueued();
        else if (this == Running) onRunning();
        else if (this == Succeeded) onSucceeded();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
