using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Enum;

namespace AmazonIotSitewise.Models.Enums;

/// <summary>
/// The current status of the dataset.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateAwsIoTSiteWiseDatasetsApi>))]
public sealed class StateAwsIoTSiteWiseDatasetsApi : OpenStringEnum<StateAwsIoTSiteWiseDatasetsApi>
{
    private StateAwsIoTSiteWiseDatasetsApi(string value) : base(value)
    {
    }

    public static readonly StateAwsIoTSiteWiseDatasetsApi Creating = new("CREATING");

    public static readonly StateAwsIoTSiteWiseDatasetsApi Active = new("ACTIVE");

    public static readonly StateAwsIoTSiteWiseDatasetsApi Updating = new("UPDATING");

    public static readonly StateAwsIoTSiteWiseDatasetsApi Deleting = new("DELETING");

    public static readonly StateAwsIoTSiteWiseDatasetsApi Failed = new("FAILED");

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
