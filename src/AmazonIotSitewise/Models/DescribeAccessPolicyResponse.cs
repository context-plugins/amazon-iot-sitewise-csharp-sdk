using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Models;
using AmazonIotSitewise.Models.Enums;

namespace AmazonIotSitewise.Models;

public record DescribeAccessPolicyResponse
{
    /// <summary>
    /// The ID of the access policy.
    /// </summary>
    [JsonPropertyName("accessPolicyId")]
    public required string AccessPolicyId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the access policy, which has the following format. arn:${Partition}:iotsitewise:${Region}:${Account}:access-policy/${AccessPolicyId}
    /// </summary>
    [JsonPropertyName("accessPolicyArn")]
    public required string AccessPolicyArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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
    /// The access policy permission. Note that a project ADMINISTRATOR is also known as a project owner.
    /// </summary>
    [JsonPropertyName("accessPolicyPermission")]
    public required AccessPolicyPermission AccessPolicyPermission
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The date the access policy was created, in Unix epoch time.
    /// </summary>
    [JsonPropertyName("accessPolicyCreationDate")]
    public required DateTimeOffset AccessPolicyCreationDate { get; init; }

    /// <summary>
    /// The date the access policy was last updated, in Unix epoch time.
    /// </summary>
    [JsonPropertyName("accessPolicyLastUpdateDate")]
    public required DateTimeOffset AccessPolicyLastUpdateDate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
