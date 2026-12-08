using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Enum;

namespace AmazonIotSitewise.Models.Enums;

/// <summary>
/// Define the type of portal. The value for IoT SiteWise Monitor (Classic) is SITEWISE_PORTAL_V1. The value for IoT SiteWise Monitor (AI-aware) is SITEWISE_PORTAL_V2.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PortalType>))]
public sealed class PortalType : OpenStringEnum<PortalType>
{
    private PortalType(string value) : base(value)
    {
    }

    public static readonly PortalType SitewisePortalV1 = new("SITEWISE_PORTAL_V1");

    public static readonly PortalType SitewisePortalV2 = new("SITEWISE_PORTAL_V2");

    public TResult Match<TResult>(Func<TResult> onSitewisePortalV1,
        Func<TResult> onSitewisePortalV2,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SitewisePortalV1 => onSitewisePortalV1(),
            _ when this == SitewisePortalV2 => onSitewisePortalV2(),
            _ => otherwise(Value)
        };

    public void Match(Action onSitewisePortalV1, Action onSitewisePortalV2, Action<string> otherwise)
    {
        if (this == SitewisePortalV1) onSitewisePortalV1();
        else if (this == SitewisePortalV2) onSitewisePortalV2();
        else otherwise(Value);
    }
}
