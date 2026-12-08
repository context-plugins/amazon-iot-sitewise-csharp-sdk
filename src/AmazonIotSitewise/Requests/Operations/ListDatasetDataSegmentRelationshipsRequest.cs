namespace AmazonIotSitewise.Requests.Operations;

/// <summary>
/// The inputs of the ListDatasetDataSegmentRelationships operation.
/// </summary>
public sealed record ListDatasetDataSegmentRelationshipsRequest
{
    /// <summary>
    /// The ID of the session dataset to list data segment relationships for.
    /// </summary>
    public required string DatasetId { get; init; }

    /// <summary>
    /// The name of the workspace that contains the dataset.
    /// </summary>
    public required string WorkspaceName { get; init; }

    /// <summary>
    /// The maximum number of results to return for each paginated request. Default: 50.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The token to be used for the next set of paginated results.
    /// </summary>
    public string? NextToken { get; init; }
}
