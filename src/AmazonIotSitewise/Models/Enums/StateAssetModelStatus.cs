using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Enum;

namespace AmazonIotSitewise.Models.Enums;

/// <summary>
/// The current state of the asset model.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateAssetModelStatus>))]
public sealed class StateAssetModelStatus : OpenStringEnum<StateAssetModelStatus>
{
    private StateAssetModelStatus(string value) : base(value)
    {
    }

    public static readonly StateAssetModelStatus Creating = new("CREATING");

    public static readonly StateAssetModelStatus Active = new("ACTIVE");

    public static readonly StateAssetModelStatus Updating = new("UPDATING");

    public static readonly StateAssetModelStatus Propagating = new("PROPAGATING");

    public static readonly StateAssetModelStatus Deleting = new("DELETING");

    public static readonly StateAssetModelStatus Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onActive,
        Func<TResult> onUpdating,
        Func<TResult> onPropagating,
        Func<TResult> onDeleting,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Active => onActive(),
            _ when this == Updating => onUpdating(),
            _ when this == Propagating => onPropagating(),
            _ when this == Deleting => onDeleting(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onActive,
        Action onUpdating,
        Action onPropagating,
        Action onDeleting,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Active) onActive();
        else if (this == Updating) onUpdating();
        else if (this == Propagating) onPropagating();
        else if (this == Deleting) onDeleting();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
