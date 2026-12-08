using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Enum;

namespace AmazonIotSitewise.Models.Enums;

/// <summary>
/// The forwarding state for the given property.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateAwsIoTSiteWiseAssetModelsApi>))]
public sealed class StateAwsIoTSiteWiseAssetModelsApi : OpenStringEnum<StateAwsIoTSiteWiseAssetModelsApi>
{
    private StateAwsIoTSiteWiseAssetModelsApi(string value) : base(value)
    {
    }

    public static readonly StateAwsIoTSiteWiseAssetModelsApi Disabled = new("DISABLED");

    public static readonly StateAwsIoTSiteWiseAssetModelsApi Enabled = new("ENABLED");

    public TResult Match<TResult>(Func<TResult> onDisabled, Func<TResult> onEnabled, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Disabled => onDisabled(),
            _ when this == Enabled => onEnabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onDisabled, Action onEnabled, Action<string> otherwise)
    {
        if (this == Disabled) onDisabled();
        else if (this == Enabled) onEnabled();
        else otherwise(Value);
    }
}
