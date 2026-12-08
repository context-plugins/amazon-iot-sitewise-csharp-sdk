using AmazonIotSitewise.Models;

namespace AmazonIotSitewise.Requests.TimeSeries;

/// <summary>
/// The inputs of the DeleteTimeSeries operation.
/// </summary>
public sealed record DeleteTimeSeriesRequest
{
    /// <summary>
    /// The alias that identifies the time series.
    /// </summary>
    public string? Alias { get; init; }

    /// <summary>
    /// The ID of the asset in which the asset property was created. This can be either the actual ID in UUID format, or else externalId: followed by the external ID, if it has one. For more information, see Referencing objects with external IDs in the IoT SiteWise User Guide.
    /// </summary>
    public string? AssetId { get; init; }

    /// <summary>
    /// The ID of the asset property. This can be either the actual ID in UUID format, or else externalId: followed by the external ID, if it has one. For more information, see Referencing objects with external IDs in the IoT SiteWise User Guide.
    /// </summary>
    public string? PropertyId { get; init; }

    /// <summary>
    /// The name of the workspace.
    /// </summary>
    public string? WorkspaceName { get; init; }

    public TimeseriesDeleteRequest? Body { get; init; }
}
