namespace AmazonIotSitewise.Requests.DataSegments;

/// <summary>
/// The inputs of the ListDatasetDataSegments operation.
/// </summary>
public sealed record ListDatasetDataSegmentsRequest
{
    /// <summary>
    /// The ID of the dataset.
    /// </summary>
    public required string DatasetId { get; init; }

    /// <summary>
    /// The name of the workspace that contains the dataset.
    /// </summary>
    public required string WorkspaceName { get; init; }

    /// <summary>
    /// The version of the dataset to list data segments for.
    /// </summary>
    public string? DatasetVersion { get; init; }

    /// <summary>
    /// The maximum number of results to return for each paginated request. Default: 50.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The token to be used for the next set of paginated results.
    /// </summary>
    public string? NextToken { get; init; }
}
