using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Extensions;
using AmazonIotSitewise.Core.Models;
using AmazonIotSitewise.Models.Enums;

namespace AmazonIotSitewise.Models;

public record DescribePortalResponse
{
    /// <summary>
    /// The ID of the portal.
    /// </summary>
    [JsonPropertyName("portalId")]
    public required string PortalId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the portal, which has the following format. arn:${Partition}:iotsitewise:${Region}:${Account}:portal/${PortalId}
    /// </summary>
    [JsonPropertyName("portalArn")]
    public required string PortalArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the portal.
    /// </summary>
    [JsonPropertyName("portalName")]
    public required string PortalName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The portal's description.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("portalDescription")]
    public string? PortalDescription { get; init; }

    /// <summary>
    /// The IAM Identity Center application generated client ID (used with IAM Identity Center API operations). IoT SiteWise includes portalClientId for only portals that use IAM Identity Center to authenticate users.
    /// </summary>
    [JsonPropertyName("portalClientId")]
    public required string PortalClientId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The URL for the IoT SiteWise Monitor portal. You can use this URL to access portals that use IAM Identity Center for authentication. For portals that use IAM for authentication, you must use the IoT SiteWise console to get a URL that you can use to access the portal.
    /// </summary>
    [JsonPropertyName("portalStartUrl")]
    public required string PortalStartUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Web Services administrator's contact email address.
    /// </summary>
    [JsonPropertyName("portalContactEmail")]
    public required string PortalContactEmail
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("portalStatus")]
    public required PortalStatus PortalStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The date the portal was created, in Unix epoch time.
    /// </summary>
    [JsonPropertyName("portalCreationDate")]
    public required DateTimeOffset PortalCreationDate { get; init; }

    /// <summary>
    /// The date the portal was last updated, in Unix epoch time.
    /// </summary>
    [JsonPropertyName("portalLastUpdateDate")]
    public required DateTimeOffset PortalLastUpdateDate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("portalLogoImageLocation")]
    public ImageLocation? PortalLogoImageLocation { get; init; }

    /// <summary>
    /// The ARN of the service role that allows the portal's users to access your IoT SiteWise resources on your behalf. For more information, see Using service roles for IoT SiteWise Monitor in the IoT SiteWise User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("roleArn")]
    public string? RoleArn { get; init; }

    /// <summary>
    /// The service to use to authenticate users to the portal.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("portalAuthMode")]
    public PortalAuthMode? PortalAuthMode { get; init; }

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

    public virtual bool Equals(DescribePortalResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PortalId.ValueEquals(other.PortalId)
            && PortalArn.ValueEquals(other.PortalArn)
            && PortalName.ValueEquals(other.PortalName)
            && PortalDescription.ValueEquals(other.PortalDescription)
            && PortalClientId.ValueEquals(other.PortalClientId)
            && PortalStartUrl.ValueEquals(other.PortalStartUrl)
            && PortalContactEmail.ValueEquals(other.PortalContactEmail)
            && PortalStatus.ValueEquals(other.PortalStatus)
            && PortalCreationDate.ValueEquals(other.PortalCreationDate)
            && PortalLastUpdateDate.ValueEquals(other.PortalLastUpdateDate)
            && PortalLogoImageLocation.ValueEquals(other.PortalLogoImageLocation)
            && RoleArn.ValueEquals(other.RoleArn)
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
        hash.AddValue(PortalId);
        hash.AddValue(PortalArn);
        hash.AddValue(PortalName);
        hash.AddValue(PortalDescription);
        hash.AddValue(PortalClientId);
        hash.AddValue(PortalStartUrl);
        hash.AddValue(PortalContactEmail);
        hash.AddValue(PortalStatus);
        hash.AddValue(PortalCreationDate);
        hash.AddValue(PortalLastUpdateDate);
        hash.AddValue(PortalLogoImageLocation);
        hash.AddValue(RoleArn);
        hash.AddValue(PortalAuthMode);
        hash.AddValue(NotificationSenderEmail);
        hash.AddValue(Alarms);
        hash.AddValue(PortalType);
        hash.AddValue(PortalTypeConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
