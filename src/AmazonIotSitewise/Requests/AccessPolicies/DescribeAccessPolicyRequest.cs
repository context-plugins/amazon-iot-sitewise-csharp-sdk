namespace AmazonIotSitewise.Requests.AccessPolicies;

/// <summary>
/// The inputs of the DescribeAccessPolicy operation.
/// </summary>
public sealed record DescribeAccessPolicyRequest
{
    /// <summary>
    /// The ID of the access policy.
    /// </summary>
    public required string AccessPolicyId { get; init; }
}
