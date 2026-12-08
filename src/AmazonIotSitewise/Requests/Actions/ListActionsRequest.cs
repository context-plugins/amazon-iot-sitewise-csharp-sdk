using AmazonIotSitewise.Models.Enums;

namespace AmazonIotSitewise.Requests.Actions;

/// <summary>
/// The inputs of the ListActions operation.
/// </summary>
public sealed record ListActionsRequest
{
    /// <summary>
    /// The type of resource.
    /// </summary>
    public required TargetResourceType TargetResourceType { get; init; }

    /// <summary>
    /// The ID of the target resource.
    /// </summary>
    public required string TargetResourceId { get; init; }

    /// <summary>
    /// The token to be used for the next set of paginated results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return for each paginated request.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The type of the resolved resource.
    /// </summary>
    public ResolveToResourceType? ResolveToResourceType { get; init; }

    /// <summary>
    /// The ID of the resolved resource.
    /// </summary>
    public string? ResolveToResourceId { get; init; }
}
