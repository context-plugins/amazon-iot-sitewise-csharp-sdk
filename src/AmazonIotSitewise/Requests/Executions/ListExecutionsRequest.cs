using AmazonIotSitewise.Models.Enums;

namespace AmazonIotSitewise.Requests.Executions;

/// <summary>
/// The inputs of the ListExecutions operation.
/// </summary>
public sealed record ListExecutionsRequest
{
    /// <summary>
    /// The type of the target resource.
    /// </summary>
    public required TargetResourceType TargetResourceType { get; init; }

    /// <summary>
    /// The ID of the target resource.
    /// </summary>
    public required string TargetResourceId { get; init; }

    /// <summary>
    /// The type of the resolved resource.
    /// </summary>
    public ResolveToResourceType? ResolveToResourceType { get; init; }

    /// <summary>
    /// The ID of the resolved resource.
    /// </summary>
    public string? ResolveToResourceId { get; init; }

    /// <summary>
    /// The token used for the next set of paginated results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results returned for each paginated request.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The type of action exectued.
    /// </summary>
    public string? ActionType { get; init; }
}
