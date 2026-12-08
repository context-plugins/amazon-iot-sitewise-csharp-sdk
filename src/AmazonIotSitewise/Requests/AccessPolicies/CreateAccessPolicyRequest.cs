using AmazonIotSitewise.Models;

namespace AmazonIotSitewise.Requests.AccessPolicies;

/// <summary>
/// The inputs of the CreateAccessPolicy operation.
/// </summary>
public sealed record CreateAccessPolicyRequest
{
    public AccessPoliciesRequest? Body { get; init; }
}
