namespace AmazonIotSitewise.Requests.Cancel;

/// <summary>
/// The inputs of the CancelEnrichmentJob operation.
/// </summary>
public sealed record CancelEnrichmentJobRequest
{
    /// <summary>
    /// The name of the IoT SiteWise workspace containing the enrichment job to cancel.
    /// </summary>
    public required string WorkspaceName { get; init; }

    /// <summary>
    /// The unique identifier of the enrichment job to cancel. This is the jobId returned by CreateEnrichmentJob.
    /// </summary>
    public required string JobId { get; init; }
}
