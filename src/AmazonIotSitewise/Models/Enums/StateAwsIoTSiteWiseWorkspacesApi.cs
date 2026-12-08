using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Enum;

namespace AmazonIotSitewise.Models.Enums;

/// <summary>
/// The current state of the workspace.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateAwsIoTSiteWiseWorkspacesApi>))]
public sealed class StateAwsIoTSiteWiseWorkspacesApi : OpenStringEnum<StateAwsIoTSiteWiseWorkspacesApi>
{
    private StateAwsIoTSiteWiseWorkspacesApi(string value) : base(value)
    {
    }

    public static readonly StateAwsIoTSiteWiseWorkspacesApi Creating = new("CREATING");

    public static readonly StateAwsIoTSiteWiseWorkspacesApi Active = new("ACTIVE");

    public static readonly StateAwsIoTSiteWiseWorkspacesApi Updating = new("UPDATING");

    public static readonly StateAwsIoTSiteWiseWorkspacesApi Deleting = new("DELETING");

    public static readonly StateAwsIoTSiteWiseWorkspacesApi Failed = new("FAILED");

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
