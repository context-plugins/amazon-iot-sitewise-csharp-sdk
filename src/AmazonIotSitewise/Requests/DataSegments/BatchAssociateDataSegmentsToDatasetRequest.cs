using AmazonIotSitewise.Models;

namespace AmazonIotSitewise.Requests.DataSegments;

/// <summary>
/// The inputs of the BatchAssociateDataSegmentsToDataset operation.
/// </summary>
public sealed record BatchAssociateDataSegmentsToDatasetRequest
{
    /// <summary>
    /// The ID of the curated dataset to associate data segments with.
    /// </summary>
    public required string DatasetId { get; init; }

    public DatasetsDataSegmentsAssociateRequest? Body { get; init; }
}
