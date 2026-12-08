namespace AmazonIotSitewise.Requests.ComputationModels;

/// <summary>
/// The inputs of the DescribeComputationModel operation.
/// </summary>
public sealed record DescribeComputationModelRequest
{
    /// <summary>
    /// The ID of the computation model.
    /// </summary>
    public required string ComputationModelId { get; init; }

    /// <summary>
    /// The version of the computation model.
    /// </summary>
    public string? ComputationModelVersion { get; init; }
}
