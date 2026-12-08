using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Extensions;
using AmazonIotSitewise.Core.Models;
using AmazonIotSitewise.Models.Enums;

namespace AmazonIotSitewise.Models;

public record PortalsRequest
{
    /// <summary>
    /// A friendly name for the portal.
    /// </summary>
    [JsonPropertyName("portalName")]
    public required string PortalName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A description for the portal.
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

    /// <summary>
    /// A unique case-sensitive identifier that you can provide to ensure the idempotency of the request. Don't reuse this client token if a new idempotent request is required.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientToken")]
    public string? ClientToken { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("portalLogoImageFile")]
    public ImageFile? PortalLogoImageFile { get; init; }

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
    /// A list of key-value pairs that contain metadata for the portal. For more information, see Tagging your IoT SiteWise resources in the IoT SiteWise User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The service to use to authenticate users to the portal. Choose from the following options: SSO – The portal uses IAM Identity Center to authenticate users and manage user permissions. Before you can create a portal that uses IAM Identity Center, you must enable IAM Identity Center. For more information, see Enabling IAM Identity Center in the IoT SiteWise User Guide. This option is only available in Amazon Web Services Regions other than the China Regions. IAM – The portal uses Identity and Access Management to authenticate users and manage user permissions. You can't change this value after y
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("portalAuthMode")]
    public PortalAuthModePortalsRequest? PortalAuthMode { get; init; }

    /// <summary>
    /// The email address that sends alarm notifications. If you use the IoT Events managed Lambda function to manage your emails, you must verify the sender email address in Amazon SES.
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

    public virtual bool Equals(PortalsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PortalName.ValueEquals(other.PortalName)
            && PortalDescription.ValueEquals(other.PortalDescription)
            && PortalContactEmail.ValueEquals(other.PortalContactEmail)
            && ClientToken.ValueEquals(other.ClientToken)
            && PortalLogoImageFile.ValueEquals(other.PortalLogoImageFile)
            && RoleArn.ValueEquals(other.RoleArn)
            && Tags.ValueEquals(other.Tags)
            && PortalAuthMode.ValueEquals(other.PortalAuthMode)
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
        hash.AddValue(ClientToken);
        hash.AddValue(PortalLogoImageFile);
        hash.AddValue(RoleArn);
        hash.AddValue(Tags);
        hash.AddValue(PortalAuthMode);
        hash.AddValue(NotificationSenderEmail);
        hash.AddValue(Alarms);
        hash.AddValue(PortalType);
        hash.AddValue(PortalTypeConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
