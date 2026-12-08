using AmazonIotSitewise.Models.Enums;

namespace AmazonIotSitewise.Requests.EnrichmentJobs;

/// <summary>
/// The inputs of the ListEnrichmentJobs operation.
/// </summary>
public sealed record ListEnrichmentJobsRequest
{
    /// <summary>
    /// The name of the IoT SiteWise workspace to list enrichment jobs from.
    /// </summary>
    public required string WorkspaceName { get; init; }

    /// <summary>
    /// Filter jobs by dataset ID. Returns only jobs analyzing data from the specified dataset.
    /// </summary>
    public string? DatasetId { get; init; }

    /// <summary>
    /// Filter by property alias (human-readable sensor name). Specify either propertyAlias or timeSeriesId, but not both. Returns only jobs analyzing the specified property alias.
    /// </summary>
    public string? PropertyAlias { get; init; }

    /// <summary>
    /// Filter by time series ID (system identifier). Specify either timeSeriesId or propertyAlias, but not both. Returns only jobs analyzing the specified time series.
    /// </summary>
    public string? TimeSeriesId { get; init; }

    /// <summary>
    /// Filter by job status. Returns only jobs in the specified status. Use RUNNING to find active jobs, or FAILED to identify jobs requiring attention.
    /// </summary>
    public StatusListEnrichmentJobs? Status { get; init; }

    /// <summary>
    /// Filter by enrichment job type. Currently only EVENT_DETECTION is supported. Use this filter to future-proof queries when additional job types are added.
    /// </summary>
    public JobType? JobType { get; init; }

    /// <summary>
    /// The exclusive start of the date range for filtering jobs by creation time. Jobs created after this timestamp are included. Use ISO 8601 format (e.g., 2024-01-01T00:00:00Z).
    /// </summary>
    public string? StartDate { get; init; }

    /// <summary>
    /// The inclusive end of the date range for filtering jobs by creation time. Jobs created on or before this timestamp are included. Use ISO 8601 format (e.g., 2024-01-31T23:59:59Z).
    /// </summary>
    public string? EndDate { get; init; }

    /// <summary>
    /// Maximum number of jobs to return per page. Defaults to 50 if not specified. Use smaller values for faster responses, larger values to reduce API calls.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// Pagination token from a previous ListEnrichmentJobs response. Include this token to retrieve the next page of results. Omit for the first request.
    /// </summary>
    public string? NextToken { get; init; }
}
