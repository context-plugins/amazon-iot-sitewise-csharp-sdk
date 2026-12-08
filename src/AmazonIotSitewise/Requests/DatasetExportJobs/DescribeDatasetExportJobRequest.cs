namespace AmazonIotSitewise.Requests.DatasetExportJobs;

/// <summary>
/// The inputs of the DescribeDatasetExportJob operation.
/// </summary>
public sealed record DescribeDatasetExportJobRequest
{
    /// <summary>
    /// The name of the workspace that contains the dataset export job.
    /// </summary>
    public required string WorkspaceName { get; init; }

    /// <summary>
    /// The unique identifier for the dataset export job.
    /// </summary>
    public required string JobId { get; init; }
}
