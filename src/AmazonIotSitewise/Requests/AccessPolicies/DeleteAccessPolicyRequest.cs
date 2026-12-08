namespace AmazonIotSitewise.Requests.AccessPolicies;

/// <summary>
/// The inputs of the DeleteAccessPolicy operation.
/// </summary>
public sealed record DeleteAccessPolicyRequest
{
    /// <summary>
    /// The ID of the access policy to be deleted.
    /// </summary>
    public required string AccessPolicyId { get; init; }

    /// <summary>
    /// A unique case-sensitive identifier that you can provide to ensure the idempotency of the request. Don't reuse this client token if a new idempotent request is required.
    /// </summary>
    public string? ClientToken { get; init; }
}
