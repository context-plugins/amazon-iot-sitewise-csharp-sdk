using System;
using System.Collections.Generic;
using AmazonIotSitewise.Models.Enums;

namespace AmazonIotSitewise.Requests.Properties;

/// <summary>
/// The inputs of the GetAssetPropertyAggregates operation.
/// </summary>
public sealed record GetAssetPropertyAggregatesRequest
{
    /// <summary>
    /// The data aggregating function.
    /// </summary>
    public required IReadOnlyList<AggregateType> AggregateTypes { get; init; }

    /// <summary>
    /// The time interval over which to aggregate data.
    /// </summary>
    public required string Resolution { get; init; }

    /// <summary>
    /// The exclusive start of the range from which to query historical data, expressed in seconds in Unix epoch time.
    /// </summary>
    public required DateTimeOffset StartDate { get; init; }

    /// <summary>
    /// The inclusive end of the range from which to query historical data, expressed in seconds in Unix epoch time.
    /// </summary>
    public required DateTimeOffset EndDate { get; init; }

    /// <summary>
    /// The ID of the asset, in UUID format.
    /// </summary>
    public string? AssetId { get; init; }

    /// <summary>
    /// The ID of the asset property, in UUID format.
    /// </summary>
    public string? PropertyId { get; init; }

    /// <summary>
    /// The alias that identifies the property, such as an OPC-UA server data stream path (for example, /company/windfarm/3/turbine/7/temperature). For more information, see Mapping industrial data streams to asset properties in the IoT SiteWise User Guide.
    /// </summary>
    public string? PropertyAlias { get; init; }

    /// <summary>
    /// The quality by which to filter asset data.
    /// </summary>
    public IReadOnlyList<QualityVariantCccbdl>? Qualities { get; init; }

    /// <summary>
    /// The chronological sorting order of the requested information. Default: ASCENDING
    /// </summary>
    public TimeOrderingVariantVepcou? TimeOrdering { get; init; }

    /// <summary>
    /// The token to be used for the next set of paginated results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return for each paginated request. A result set is returned in the two cases, whichever occurs first. The size of the result set is equal to 1 MB. The number of data points in the result set is equal to the value of maxResults. The maximum value of maxResults is 2500.
    /// </summary>
    public int? MaxResults { get; init; }
}
