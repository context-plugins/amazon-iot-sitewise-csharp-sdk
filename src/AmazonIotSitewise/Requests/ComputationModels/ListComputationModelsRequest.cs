using AmazonIotSitewise.Models.Enums;

namespace AmazonIotSitewise.Requests.ComputationModels;

/// <summary>
/// The inputs of the ListComputationModels operation.
/// </summary>
public sealed record ListComputationModelsRequest
{
    /// <summary>
    /// The type of computation model. If a computationModelType is not provided, all types of computation models are returned.
    /// </summary>
    public ComputationModelType? ComputationModelType { get; init; }

    /// <summary>
    /// The token to be used for the next set of paginated results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return for each paginated request.
    /// </summary>
    public int? MaxResults { get; init; }
}
