using AmazonIotSitewise.Models;

namespace AmazonIotSitewise.Requests.ComputationModels;

/// <summary>
/// The inputs of the CreateComputationModel operation.
/// </summary>
public sealed record CreateComputationModelRequest
{
    public ComputationModelsRequest? Body { get; init; }
}
