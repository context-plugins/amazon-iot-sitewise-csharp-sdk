using AmazonIotSitewise.Models.Enums;

namespace AmazonIotSitewise.Requests.DatasetExportJobs;

/// <summary>
/// The inputs of the ListDatasetExportJobs operation.
/// </summary>
public sealed record ListDatasetExportJobsRequest
{
    /// <summary>
    /// The name of the workspace whose dataset export jobs should be listed.
    /// </summary>
    public required string WorkspaceName { get; init; }

    /// <summary>
    /// The optional filter that returns only jobs matching the given filter value. Defaults to ALL.
    /// </summary>
    public FilterAwsIoTSiteWiseDatasetExportJobsApi? Filter { get; init; }

    /// <summary>
    /// The maximum number of results to return for each paginated request.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The token to be used for the next set of paginated results.
    /// </summary>
    public string? NextToken { get; init; }
}
