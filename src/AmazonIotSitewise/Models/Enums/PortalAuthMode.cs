using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Enum;

namespace AmazonIotSitewise.Models.Enums;

/// <summary>
/// The service to use to authenticate users to the portal.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PortalAuthMode>))]
public sealed class PortalAuthMode : OpenStringEnum<PortalAuthMode>
{
    private PortalAuthMode(string value) : base(value)
    {
    }

    public static readonly PortalAuthMode Iam = new("IAM");

    public static readonly PortalAuthMode Sso = new("SSO");

    public TResult Match<TResult>(Func<TResult> onIam, Func<TResult> onSso, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Iam => onIam(),
            _ when this == Sso => onSso(),
            _ => otherwise(Value)
        };

    public void Match(Action onIam, Action onSso, Action<string> otherwise)
    {
        if (this == Iam) onIam();
        else if (this == Sso) onSso();
        else otherwise(Value);
    }
}
