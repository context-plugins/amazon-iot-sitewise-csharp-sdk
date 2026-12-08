using AmazonIotSitewise.Models;

namespace AmazonIotSitewise.Requests.EnrichmentJobs;

/// <summary>
/// The inputs of the CreateEnrichmentJob operation.
/// </summary>
public sealed record CreateEnrichmentJobRequest
{
    /// <summary>
    /// The name of the IoT SiteWise workspace containing the video data to analyze.
    /// </summary>
    public required string WorkspaceName { get; init; }

    public WorkspacesEnrichmentJobsRequest? Body { get; init; }
}
