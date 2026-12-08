using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Enum;

namespace AmazonIotSitewise.Models.Enums;

/// <summary>
/// The current execution state of the pipeline. Can only be CANCELLING or CANCELLED.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateAwsIoTSiteWiseCancelApi>))]
public sealed class StateAwsIoTSiteWiseCancelApi : OpenStringEnum<StateAwsIoTSiteWiseCancelApi>
{
    private StateAwsIoTSiteWiseCancelApi(string value) : base(value)
    {
    }

    public static readonly StateAwsIoTSiteWiseCancelApi NotStarted = new("NOT_STARTED");

    public static readonly StateAwsIoTSiteWiseCancelApi Running = new("RUNNING");

    public static readonly StateAwsIoTSiteWiseCancelApi Succeeded = new("SUCCEEDED");

    public static readonly StateAwsIoTSiteWiseCancelApi Failed = new("FAILED");

    public static readonly StateAwsIoTSiteWiseCancelApi Cancelling = new("CANCELLING");

    public static readonly StateAwsIoTSiteWiseCancelApi Cancelled = new("CANCELLED");

    public TResult Match<TResult>(Func<TResult> onNotStarted,
        Func<TResult> onRunning,
        Func<TResult> onSucceeded,
        Func<TResult> onFailed,
        Func<TResult> onCancelling,
        Func<TResult> onCancelled,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == NotStarted => onNotStarted(),
            _ when this == Running => onRunning(),
            _ when this == Succeeded => onSucceeded(),
            _ when this == Failed => onFailed(),
            _ when this == Cancelling => onCancelling(),
            _ when this == Cancelled => onCancelled(),
            _ => otherwise(Value)
        };

    public void Match(Action onNotStarted,
        Action onRunning,
        Action onSucceeded,
        Action onFailed,
        Action onCancelling,
        Action onCancelled,
        Action<string> otherwise)
    {
        if (this == NotStarted) onNotStarted();
        else if (this == Running) onRunning();
        else if (this == Succeeded) onSucceeded();
        else if (this == Failed) onFailed();
        else if (this == Cancelling) onCancelling();
        else if (this == Cancelled) onCancelled();
        else otherwise(Value);
    }
}
