namespace AmazonIotSitewise.Requests.Datasets;

/// <summary>
/// The inputs of the DeleteDataset operation.
/// </summary>
public sealed record DeleteDatasetRequest
{
    /// <summary>
    /// The ID of the dataset.
    /// </summary>
    public required string DatasetId { get; init; }

    /// <summary>
    /// The name of the workspace that contains the dataset.
    /// </summary>
    public string? WorkspaceName { get; init; }

    /// <summary>
    /// A unique case-sensitive identifier that you can provide to ensure the idempotency of the request. Don't reuse this client token if a new idempotent request is required.
    /// </summary>
    public string? ClientToken { get; init; }
}
