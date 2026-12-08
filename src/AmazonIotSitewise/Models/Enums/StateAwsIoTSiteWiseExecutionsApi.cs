using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Enum;

namespace AmazonIotSitewise.Models.Enums;

/// <summary>
/// Current state of the compute node execution.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateAwsIoTSiteWiseExecutionsApi>))]
public sealed class StateAwsIoTSiteWiseExecutionsApi : OpenStringEnum<StateAwsIoTSiteWiseExecutionsApi>
{
    private StateAwsIoTSiteWiseExecutionsApi(string value) : base(value)
    {
    }

    public static readonly StateAwsIoTSiteWiseExecutionsApi NotStarted = new("NOT_STARTED");

    public static readonly StateAwsIoTSiteWiseExecutionsApi Queued = new("QUEUED");

    public static readonly StateAwsIoTSiteWiseExecutionsApi Running = new("RUNNING");

    public static readonly StateAwsIoTSiteWiseExecutionsApi Succeeded = new("SUCCEEDED");

    public static readonly StateAwsIoTSiteWiseExecutionsApi Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onNotStarted,
        Func<TResult> onQueued,
        Func<TResult> onRunning,
        Func<TResult> onSucceeded,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == NotStarted => onNotStarted(),
            _ when this == Queued => onQueued(),
            _ when this == Running => onRunning(),
            _ when this == Succeeded => onSucceeded(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onNotStarted,
        Action onQueued,
        Action onRunning,
        Action onSucceeded,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == NotStarted) onNotStarted();
        else if (this == Queued) onQueued();
        else if (this == Running) onRunning();
        else if (this == Succeeded) onSucceeded();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
