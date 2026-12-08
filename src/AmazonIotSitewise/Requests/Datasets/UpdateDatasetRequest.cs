using AmazonIotSitewise.Models;

namespace AmazonIotSitewise.Requests.Datasets;

/// <summary>
/// The inputs of the UpdateDataset operation.
/// </summary>
public sealed record UpdateDatasetRequest
{
    /// <summary>
    /// The ID of the dataset.
    /// </summary>
    public required string DatasetId { get; init; }

    public DatasetsRequestUpdateDataset? Body { get; init; }
}
