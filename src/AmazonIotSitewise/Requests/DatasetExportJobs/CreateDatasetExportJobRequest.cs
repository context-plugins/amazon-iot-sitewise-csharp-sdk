using AmazonIotSitewise.Models;

namespace AmazonIotSitewise.Requests.DatasetExportJobs;

/// <summary>
/// The inputs of the CreateDatasetExportJob operation.
/// </summary>
public sealed record CreateDatasetExportJobRequest
{
    /// <summary>
    /// The name of the workspace in which to create the dataset export job.
    /// </summary>
    public required string WorkspaceName { get; init; }

    public WorkspacesDatasetExportJobsRequest? Body { get; init; }
}
