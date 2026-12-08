using System.Collections.Generic;

namespace AmazonIotSitewise.Requests.Tags;

/// <summary>
/// The inputs of the UntagResource operation.
/// </summary>
public sealed record UntagResourceRequest
{
    /// <summary>
    /// The ARN of the resource to untag.
    /// </summary>
    public required string ResourceArn { get; init; }

    /// <summary>
    /// A list of keys for tags to remove from the resource.
    /// </summary>
    public required IReadOnlyList<string> TagKeys { get; init; }
}
