using AmazonIotSitewise.Models.Enums;

namespace AmazonIotSitewise.Requests.Jobs;

/// <summary>
/// The inputs of the ListBulkImportJobs operation.
/// </summary>
public sealed record ListBulkImportJobsRequest
{
    /// <summary>
    /// The token to be used for the next set of paginated results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return for each paginated request.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// You can use a filter to select the bulk import jobs that you want to retrieve.
    /// </summary>
    public FilterAwsIoTSiteWiseJobsApi? Filter { get; init; }

    /// <summary>
    /// The name of the workspace.
    /// </summary>
    public string? WorkspaceName { get; init; }
}
