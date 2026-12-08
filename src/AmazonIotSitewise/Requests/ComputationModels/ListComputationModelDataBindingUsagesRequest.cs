using AmazonIotSitewise.Models;

namespace AmazonIotSitewise.Requests.ComputationModels;

/// <summary>
/// The inputs of the ListComputationModelDataBindingUsages operation.
/// </summary>
public sealed record ListComputationModelDataBindingUsagesRequest
{
    public ComputationModelsDataBindingUsagesRequest? Body { get; init; }
}
