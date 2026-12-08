using AmazonIotSitewise.Models;

namespace AmazonIotSitewise.Requests.AccessPolicies;

/// <summary>
/// The inputs of the UpdateAccessPolicy operation.
/// </summary>
public sealed record UpdateAccessPolicyRequest
{
    /// <summary>
    /// The ID of the access policy.
    /// </summary>
    public required string AccessPolicyId { get; init; }

    public AccessPoliciesRequestUpdateAccessPolicy? Body { get; init; }
}
