using AmazonIotSitewise.Models.Enums;

namespace AmazonIotSitewise.Requests.Assets;

/// <summary>
/// The inputs of the ListAssetProperties operation.
/// </summary>
public sealed record ListAssetPropertiesRequest
{
    /// <summary>
    /// The ID of the asset. This can be either the actual ID in UUID format, or else externalId: followed by the external ID, if it has one. For more information, see Referencing objects with external IDs in the IoT SiteWise User Guide.
    /// </summary>
    public required string AssetId { get; init; }

    /// <summary>
    /// The token to be used for the next set of paginated results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return for each paginated request. If not specified, the default value is 50.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// Filters the requested list of asset properties. You can choose one of the following options: ALL – The list includes all asset properties for a given asset model ID. BASE – The list includes only base asset properties for a given asset model ID. Default: BASE
    /// </summary>
    public FilterListAssetProperties? Filter { get; init; }
}
