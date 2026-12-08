using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Enum;

namespace AmazonIotSitewise.Models.Enums;

/// <summary>
/// The current state of the portal.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateAwsIoTSiteWisePortalsApi>))]
public sealed class StateAwsIoTSiteWisePortalsApi : OpenStringEnum<StateAwsIoTSiteWisePortalsApi>
{
    private StateAwsIoTSiteWisePortalsApi(string value) : base(value)
    {
    }

    public static readonly StateAwsIoTSiteWisePortalsApi Creating = new("CREATING");

    public static readonly StateAwsIoTSiteWisePortalsApi Pending = new("PENDING");

    public static readonly StateAwsIoTSiteWisePortalsApi Updating = new("UPDATING");

    public static readonly StateAwsIoTSiteWisePortalsApi Deleting = new("DELETING");

    public static readonly StateAwsIoTSiteWisePortalsApi Active = new("ACTIVE");

    public static readonly StateAwsIoTSiteWisePortalsApi Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onPending,
        Func<TResult> onUpdating,
        Func<TResult> onDeleting,
        Func<TResult> onActive,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Pending => onPending(),
            _ when this == Updating => onUpdating(),
            _ when this == Deleting => onDeleting(),
            _ when this == Active => onActive(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onPending,
        Action onUpdating,
        Action onDeleting,
        Action onActive,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Pending) onPending();
        else if (this == Updating) onUpdating();
        else if (this == Deleting) onDeleting();
        else if (this == Active) onActive();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
