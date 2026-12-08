using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Extensions;
using AmazonIotSitewise.Core.Models;
using AmazonIotSitewise.Models.Enums;

namespace AmazonIotSitewise.Models;

public record PortalsRequestUpdatePortal
{
    /// <summary>
    /// A new friendly name for the portal.
    /// </summary>
    [JsonPropertyName("portalName")]
    public required string PortalName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A new description for the portal.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("portalDescription")]
    public string? PortalDescription { get; init; }

    /// <summary>
    /// The Amazon Web Services administrator's contact email address.
    /// </summary>
    [JsonPropertyName("portalContactEmail")]
    public required string PortalContactEmail
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("portalLogoImage")]
    public Image? PortalLogoImage { get; init; }

    /// <summary>
    /// The ARN of a service role that allows the portal's users to access your IoT SiteWise resources on your behalf. For more information, see Using service roles for IoT SiteWise Monitor in the IoT SiteWise User Guide.
    /// </summary>
    [JsonPropertyName("roleArn")]
    public required string RoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A unique case-sensitive identifier that you can provide to ensure the idempotency of the request. Don't reuse this client token if a new idempotent request is required.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientToken")]
    public string? ClientToken { get; init; }

    /// <summary>
    /// The email address that sends alarm notifications.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("notificationSenderEmail")]
    public string? NotificationSenderEmail { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("alarms")]
    public Alarms? Alarms { get; init; }

    /// <summary>
    /// Define the type of portal. The value for IoT SiteWise Monitor (Classic) is SITEWISE_PORTAL_V1. The value for IoT SiteWise Monitor (AI-aware) is SITEWISE_PORTAL_V2.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("portalType")]
    public PortalType? PortalType { get; init; }

    /// <summary>
    /// The configuration entry associated with the specific portal type. The value for IoT SiteWise Monitor (Classic) is SITEWISE_PORTAL_V1. The value for IoT SiteWise Monitor (AI-aware) is SITEWISE_PORTAL_V2.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("portalTypeConfiguration")]
    public IReadOnlyDictionary<string, PortalTypeEntry>? PortalTypeConfiguration
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PortalsRequestUpdatePortal? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PortalName.ValueEquals(other.PortalName)
            && PortalDescription.ValueEquals(other.PortalDescription)
            && PortalContactEmail.ValueEquals(other.PortalContactEmail)
            && PortalLogoImage.ValueEquals(other.PortalLogoImage)
            && RoleArn.ValueEquals(other.RoleArn)
            && ClientToken.ValueEquals(other.ClientToken)
            && NotificationSenderEmail.ValueEquals(other.NotificationSenderEmail)
            && Alarms.ValueEquals(other.Alarms)
            && PortalType.ValueEquals(other.PortalType)
            && PortalTypeConfiguration.ValueEquals(other.PortalTypeConfiguration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PortalName);
        hash.AddValue(PortalDescription);
        hash.AddValue(PortalContactEmail);
        hash.AddValue(PortalLogoImage);
        hash.AddValue(RoleArn);
        hash.AddValue(ClientToken);
        hash.AddValue(NotificationSenderEmail);
        hash.AddValue(Alarms);
        hash.AddValue(PortalType);
        hash.AddValue(PortalTypeConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
