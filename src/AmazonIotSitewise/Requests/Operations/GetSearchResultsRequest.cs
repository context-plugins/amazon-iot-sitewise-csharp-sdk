namespace AmazonIotSitewise.Requests.Operations;

/// <summary>
/// The inputs of the GetSearchResults operation.
/// </summary>
public sealed record GetSearchResultsRequest
{
    /// <summary>
    /// The identifier of the search whose results are retrieved.
    /// </summary>
    public required string SearchId { get; init; }

    /// <summary>
    /// The name of the workspace the search belongs to.
    /// </summary>
    public required string WorkspaceName { get; init; }

    /// <summary>
    /// The maximum number of results to return in a single page. Valid range is 1 to 10,000; if omitted, a service-defined default is used.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The pagination token returned by a previous GetSearchResults call. Provide it to retrieve the next page of results; omit it to retrieve the first page.
    /// </summary>
    public string? NextToken { get; init; }
}
