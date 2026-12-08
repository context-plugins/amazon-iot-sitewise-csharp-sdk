using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Enum;

namespace AmazonIotSitewise.Models.Enums;

/// <summary>
/// The current notification state.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateAwsIoTSiteWiseAssetsApi>))]
public sealed class StateAwsIoTSiteWiseAssetsApi : OpenStringEnum<StateAwsIoTSiteWiseAssetsApi>
{
    private StateAwsIoTSiteWiseAssetsApi(string value) : base(value)
    {
    }

    public static readonly StateAwsIoTSiteWiseAssetsApi Enabled = new("ENABLED");

    public static readonly StateAwsIoTSiteWiseAssetsApi Disabled = new("DISABLED");

    public TResult Match<TResult>(Func<TResult> onEnabled, Func<TResult> onDisabled, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabled => onEnabled(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabled, Action onDisabled, Action<string> otherwise)
    {
        if (this == Enabled) onEnabled();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}
