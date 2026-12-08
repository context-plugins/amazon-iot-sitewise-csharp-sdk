using AmazonIotSitewise.Models.Enums;

namespace AmazonIotSitewise.Requests.AccessPolicies;

/// <summary>
/// The inputs of the ListAccessPolicies operation.
/// </summary>
public sealed record ListAccessPoliciesRequest
{
    /// <summary>
    /// The type of identity (IAM Identity Center user, IAM Identity Center group, or IAM user). This parameter is required if you specify identityId.
    /// </summary>
    public IdentityType? IdentityType { get; init; }

    /// <summary>
    /// The ID of the identity. This parameter is required if you specify USER or GROUP for identityType.
    /// </summary>
    public string? IdentityId { get; init; }

    /// <summary>
    /// The type of resource (portal or project). This parameter is required if you specify resourceId.
    /// </summary>
    public ResourceType? ResourceType { get; init; }

    /// <summary>
    /// The ID of the resource. This parameter is required if you specify resourceType.
    /// </summary>
    public string? ResourceId { get; init; }

    /// <summary>
    /// The ARN of the IAM user. For more information, see IAM ARNs in the IAM User Guide. This parameter is required if you specify IAM for identityType.
    /// </summary>
    public string? IamArn { get; init; }

    /// <summary>
    /// The token to be used for the next set of paginated results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return for each paginated request. Default: 50
    /// </summary>
    public int? MaxResults { get; init; }
}
