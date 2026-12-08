using AmazonIotSitewise.Models.Enums;

namespace AmazonIotSitewise.Requests.TimeSeries;

/// <summary>
/// The inputs of the ListTimeSeries operation.
/// </summary>
public sealed record ListTimeSeriesRequest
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
    /// The ID of the asset in which the asset property was created. This can be either the actual ID in UUID format, or else externalId: followed by the external ID, if it has one. For more information, see Referencing objects with external IDs in the IoT SiteWise User Guide.
    /// </summary>
    public string? AssetId { get; init; }

    /// <summary>
    /// The alias prefix of the time series.
    /// </summary>
    public string? AliasPrefix { get; init; }

    /// <summary>
    /// The type of the time series. The time series type can be one of the following values: ASSOCIATED – The time series is associated with an asset property. DISASSOCIATED – The time series isn't associated with any asset property.
    /// </summary>
    public TimeSeriesType? TimeSeriesType { get; init; }

    /// <summary>
    /// The name of the workspace.
    /// </summary>
    public string? WorkspaceName { get; init; }
}
