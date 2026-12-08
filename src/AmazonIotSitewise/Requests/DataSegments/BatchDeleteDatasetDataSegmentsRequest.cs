using AmazonIotSitewise.Models;

namespace AmazonIotSitewise.Requests.DataSegments;

/// <summary>
/// The inputs of the BatchDeleteDatasetDataSegments operation.
/// </summary>
public sealed record BatchDeleteDatasetDataSegmentsRequest
{
    /// <summary>
    /// The ID of the session dataset from which to delete data segments.
    /// </summary>
    public required string DatasetId { get; init; }

    public DatasetsDataSegmentsBatchDeleteRequest? Body { get; init; }
}
