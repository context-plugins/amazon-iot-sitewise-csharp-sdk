using AmazonIotSitewise.Models.Enums;

namespace AmazonIotSitewise.Requests.Assets;

/// <summary>
/// The inputs of the ListAssets operation.
/// </summary>
public sealed record ListAssetsRequest
{
    /// <summary>
    /// The token to be used for the next set of paginated results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return for each paginated request. Default: 50
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The ID of the asset model by which to filter the list of assets. This parameter is required if you choose ALL for filter. This can be either the actual ID in UUID format, or else externalId: followed by the external ID, if it has one. For more information, see Referencing objects with external IDs in the IoT SiteWise User Guide.
    /// </summary>
    public string? AssetModelId { get; init; }

    /// <summary>
    /// The filter for the requested list of assets. Choose one of the following options: ALL – The list includes all assets for a given asset model ID. The assetModelId parameter is required if you filter by ALL. TOP_LEVEL – The list includes only top-level assets in the asset hierarchy tree. Default: ALL
    /// </summary>
    public FilterAwsIoTSiteWiseAssetsApi? Filter { get; init; }
}
