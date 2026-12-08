namespace AmazonIotSitewise.Requests.ComputationModels;

/// <summary>
/// The inputs of the DeleteComputationModel operation.
/// </summary>
public sealed record DeleteComputationModelRequest
{
    /// <summary>
    /// The ID of the computation model.
    /// </summary>
    public required string ComputationModelId { get; init; }

    /// <summary>
    /// A unique case-sensitive identifier that you can provide to ensure the idempotency of the request. Don't reuse this client token if a new idempotent request is required.
    /// </summary>
    public string? ClientToken { get; init; }
}
