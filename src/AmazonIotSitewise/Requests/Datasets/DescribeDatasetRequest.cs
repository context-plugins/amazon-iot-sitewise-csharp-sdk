namespace AmazonIotSitewise.Requests.Datasets;

/// <summary>
/// The inputs of the DescribeDataset operation.
/// </summary>
public sealed record DescribeDatasetRequest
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
    /// The version of the dataset.
    /// </summary>
    public string? DatasetVersion { get; init; }
}
