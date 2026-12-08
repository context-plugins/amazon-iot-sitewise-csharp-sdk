using System.Collections.Generic;
using AmazonIotSitewise.Models.Enums;

namespace AmazonIotSitewise.Requests.AssetModels;

/// <summary>
/// The inputs of the ListAssetModels operation.
/// </summary>
public sealed record ListAssetModelsRequest
{
    /// <summary>
    /// The type of asset model. If you don't provide an assetModelTypes, all types of asset models are returned. ASSET_MODEL – An asset model that you can use to create assets. Can't be included as a component in another asset model. COMPONENT_MODEL – A reusable component that you can include in the composite models of other asset models. You can't create assets directly from this type of asset model. INTERFACE – An interface is a type of model that defines a standard structure that can be applied to different asset models.
    /// </summary>
    public IReadOnlyList<AssetModelTypeListAssetModels>? AssetModelTypes { get; init; }

    /// <summary>
    /// The token to be used for the next set of paginated results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return for each paginated request. Default: 50
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The version alias that specifies the latest or active version of the asset model. The details are returned in the response. The default value is LATEST. See Asset model versions in the IoT SiteWise User Guide.
    /// </summary>
    public string? AssetModelVersion { get; init; }
}
