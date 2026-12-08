using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Enum;

namespace AmazonIotSitewise.Models.Enums;

/// <summary>
/// The permission level for this access policy. Note that a project ADMINISTRATOR is also known as a project owner.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AccessPolicyPermissionAccessPoliciesRequest>))]
public sealed class AccessPolicyPermissionAccessPoliciesRequest : OpenStringEnum<AccessPolicyPermissionAccessPoliciesRequest>
{
    private AccessPolicyPermissionAccessPoliciesRequest(string value) : base(value)
    {
    }

    public static readonly AccessPolicyPermissionAccessPoliciesRequest Administrator = new("ADMINISTRATOR");

    public static readonly AccessPolicyPermissionAccessPoliciesRequest Viewer = new("VIEWER");

    public TResult Match<TResult>(Func<TResult> onAdministrator,
        Func<TResult> onViewer,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Administrator => onAdministrator(),
            _ when this == Viewer => onViewer(),
            _ => otherwise(Value)
        };

    public void Match(Action onAdministrator, Action onViewer, Action<string> otherwise)
    {
        if (this == Administrator) onAdministrator();
        else if (this == Viewer) onViewer();
        else otherwise(Value);
    }
}
