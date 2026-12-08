using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Enum;

namespace AmazonIotSitewise.Models.Enums;

/// <summary>
/// The service to use to authenticate users to the portal. Choose from the following options: SSO – The portal uses IAM Identity Center to authenticate users and manage user permissions. Before you can create a portal that uses IAM Identity Center, you must enable IAM Identity Center. For more information, see Enabling IAM Identity Center in the IoT SiteWise User Guide. This option is only available in Amazon Web Services Regions other than the China Regions. IAM – The portal uses Identity and Access Management to authenticate users and manage user permissions. You can't change this value after y
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PortalAuthModePortalsRequest>))]
public sealed class PortalAuthModePortalsRequest : OpenStringEnum<PortalAuthModePortalsRequest>
{
    private PortalAuthModePortalsRequest(string value) : base(value)
    {
    }

    public static readonly PortalAuthModePortalsRequest Iam = new("IAM");

    public static readonly PortalAuthModePortalsRequest Sso = new("SSO");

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
