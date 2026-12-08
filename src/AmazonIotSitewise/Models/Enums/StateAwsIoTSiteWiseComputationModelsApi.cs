using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Enum;

namespace AmazonIotSitewise.Models.Enums;

/// <summary>
/// The current state of the computation model.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateAwsIoTSiteWiseComputationModelsApi>))]
public sealed class StateAwsIoTSiteWiseComputationModelsApi : OpenStringEnum<StateAwsIoTSiteWiseComputationModelsApi>
{
    private StateAwsIoTSiteWiseComputationModelsApi(string value) : base(value)
    {
    }

    public static readonly StateAwsIoTSiteWiseComputationModelsApi Creating = new("CREATING");

    public static readonly StateAwsIoTSiteWiseComputationModelsApi Active = new("ACTIVE");

    public static readonly StateAwsIoTSiteWiseComputationModelsApi Updating = new("UPDATING");

    public static readonly StateAwsIoTSiteWiseComputationModelsApi Deleting = new("DELETING");

    public static readonly StateAwsIoTSiteWiseComputationModelsApi Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onActive,
        Func<TResult> onUpdating,
        Func<TResult> onDeleting,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Active => onActive(),
            _ when this == Updating => onUpdating(),
            _ when this == Deleting => onDeleting(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onActive,
        Action onUpdating,
        Action onDeleting,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Active) onActive();
        else if (this == Updating) onUpdating();
        else if (this == Deleting) onDeleting();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
