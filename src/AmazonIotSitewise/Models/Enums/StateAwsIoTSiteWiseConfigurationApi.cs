using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Enum;

namespace AmazonIotSitewise.Models.Enums;

/// <summary>
/// The current state of the configuration.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateAwsIoTSiteWiseConfigurationApi>))]
public sealed class StateAwsIoTSiteWiseConfigurationApi : OpenStringEnum<StateAwsIoTSiteWiseConfigurationApi>
{
    private StateAwsIoTSiteWiseConfigurationApi(string value) : base(value)
    {
    }

    public static readonly StateAwsIoTSiteWiseConfigurationApi Active = new("ACTIVE");

    public static readonly StateAwsIoTSiteWiseConfigurationApi UpdateInProgress = new("UPDATE_IN_PROGRESS");

    public static readonly StateAwsIoTSiteWiseConfigurationApi UpdateFailed = new("UPDATE_FAILED");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onUpdateInProgress,
        Func<TResult> onUpdateFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == UpdateInProgress => onUpdateInProgress(),
            _ when this == UpdateFailed => onUpdateFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onUpdateInProgress, Action onUpdateFailed, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == UpdateInProgress) onUpdateInProgress();
        else if (this == UpdateFailed) onUpdateFailed();
        else otherwise(Value);
    }
}
