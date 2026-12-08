using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Models;

namespace AmazonIotSitewise.Models;

public record CreatePortalResponse
{
    /// <summary>
    /// The ID of the created portal.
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
    /// The URL for the IoT SiteWise Monitor portal. You can use this URL to access portals that use IAM Identity Center for authentication. For portals that use IAM for authentication, you must use the IoT SiteWise console to get a URL that you can use to access the portal.
    /// </summary>
    [JsonPropertyName("portalStartUrl")]
    public required string PortalStartUrl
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
    /// The associated IAM Identity Center application ID, if the portal uses IAM Identity Center.
    /// </summary>
    [JsonPropertyName("ssoApplicationId")]
    public required string SsoApplicationId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
