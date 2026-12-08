using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Models;
using AmazonIotSitewise.Models.Enums;

namespace AmazonIotSitewise.Models;

public record AccessPoliciesRequestUpdateAccessPolicy
{
    [JsonPropertyName("accessPolicyIdentity")]
    public required Identity AccessPolicyIdentity
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("accessPolicyResource")]
    public required Resource AccessPolicyResource
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The permission level for this access policy. Note that a project ADMINISTRATOR is also known as a project owner.
    /// </summary>
    [JsonPropertyName("accessPolicyPermission")]
    public required AccessPolicyPermissionAccessPoliciesRequest AccessPolicyPermission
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

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
