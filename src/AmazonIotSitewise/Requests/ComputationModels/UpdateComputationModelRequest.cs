using AmazonIotSitewise.Models;

namespace AmazonIotSitewise.Requests.ComputationModels;

/// <summary>
/// The inputs of the UpdateComputationModel operation.
/// </summary>
public sealed record UpdateComputationModelRequest
{
    /// <summary>
    /// The ID of the computation model.
    /// </summary>
    public required string ComputationModelId { get; init; }

    public ComputationModelsRequestUpdateComputationModel? Body { get; init; }
}
