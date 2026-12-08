using AmazonIotSitewise.Models.Enums;

namespace AmazonIotSitewise.Requests.Operations;

/// <summary>
/// The inputs of the DescribeComputationModelExecutionSummary operation.
/// </summary>
public sealed record DescribeComputationModelExecutionSummaryRequest
{
    /// <summary>
    /// The ID of the computation model.
    /// </summary>
    public required string ComputationModelId { get; init; }

    /// <summary>
    /// The type of the resolved resource.
    /// </summary>
    public ResolveToResourceType? ResolveToResourceType { get; init; }

    /// <summary>
    /// The ID of the resolved resource.
    /// </summary>
    public string? ResolveToResourceId { get; init; }
}
