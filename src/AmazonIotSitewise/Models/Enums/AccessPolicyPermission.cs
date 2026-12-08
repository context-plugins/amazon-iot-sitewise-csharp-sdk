using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Enum;

namespace AmazonIotSitewise.Models.Enums;

/// <summary>
/// The access policy permission. Note that a project ADMINISTRATOR is also known as a project owner.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AccessPolicyPermission>))]
public sealed class AccessPolicyPermission : OpenStringEnum<AccessPolicyPermission>
{
    private AccessPolicyPermission(string value) : base(value)
    {
    }

    public static readonly AccessPolicyPermission Administrator = new("ADMINISTRATOR");

    public static readonly AccessPolicyPermission Viewer = new("VIEWER");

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
