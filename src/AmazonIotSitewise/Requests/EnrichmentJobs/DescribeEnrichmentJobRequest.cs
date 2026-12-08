namespace AmazonIotSitewise.Requests.EnrichmentJobs;

/// <summary>
/// The inputs of the DescribeEnrichmentJob operation.
/// </summary>
public sealed record DescribeEnrichmentJobRequest
{
    /// <summary>
    /// The name of the IoT SiteWise workspace containing the enrichment job.
    /// </summary>
    public required string WorkspaceName { get; init; }

    /// <summary>
    /// The unique identifier of the enrichment job to retrieve. This is the jobId returned by CreateEnrichmentJob.
    /// </summary>
    public required string JobId { get; init; }
}
