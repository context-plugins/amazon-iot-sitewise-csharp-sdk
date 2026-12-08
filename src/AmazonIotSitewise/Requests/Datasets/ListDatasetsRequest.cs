using AmazonIotSitewise.Models.Enums;

namespace AmazonIotSitewise.Requests.Datasets;

/// <summary>
/// The inputs of the ListDatasets operation.
/// </summary>
public sealed record ListDatasetsRequest
{
    /// <summary>
    /// The type of data source for the dataset.
    /// </summary>
    public required SourceTypeListDatasets SourceType { get; init; }

    /// <summary>
    /// The name of the workspace to filter datasets by.
    /// </summary>
    public string? WorkspaceName { get; init; }

    /// <summary>
    /// The type of dataset to filter by: a session dataset, a curated dataset, or a connection to an external datasource.
    /// </summary>
    public DatasetTypeListDatasets? DatasetType { get; init; }

    /// <summary>
    /// The token for the next set of results, or null if there are no additional results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return for each paginated request.
    /// </summary>
    public int? MaxResults { get; init; }
}
