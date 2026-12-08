using AmazonIotSitewise.Models;

namespace AmazonIotSitewise.Requests.DataSegments;

/// <summary>
/// The inputs of the BatchDisassociateDataSegmentsFromDataset operation.
/// </summary>
public sealed record BatchDisassociateDataSegmentsFromDatasetRequest
{
    /// <summary>
    /// The ID of the curated dataset to disassociate data segments from.
    /// </summary>
    public required string DatasetId { get; init; }

    public DatasetsDataSegmentsDisassociateRequest? Body { get; init; }
}
