using AmazonIotSitewise.Models.Enums;

namespace AmazonIotSitewise.Requests.Properties;

/// <summary>
/// The inputs of the GetInterpolatedAssetPropertyValues operation.
/// </summary>
public sealed record GetInterpolatedAssetPropertyValuesRequest
{
    /// <summary>
    /// The exclusive start of the range from which to interpolate data, expressed in seconds in Unix epoch time.
    /// </summary>
    public required int StartTimeInSeconds { get; init; }

    /// <summary>
    /// The inclusive end of the range from which to interpolate data, expressed in seconds in Unix epoch time.
    /// </summary>
    public required int EndTimeInSeconds { get; init; }

    /// <summary>
    /// The quality of the asset property value. You can use this parameter as a filter to choose only the asset property values that have a specific quality.
    /// </summary>
    public required QualityVariantCccbdl Quality { get; init; }

    /// <summary>
    /// The time interval in seconds over which to interpolate data. Each interval starts when the previous one ends.
    /// </summary>
    public required int IntervalInSeconds { get; init; }

    /// <summary>
    /// The interpolation type. Valid values: LINEAR_INTERPOLATION | LOCF_INTERPOLATION LINEAR_INTERPOLATION – Estimates missing data using linear interpolation. For example, you can use this operation to return the interpolated temperature values for a wind turbine every 24 hours over a duration of 7 days. If the interpolation starts July 1, 2021, at 9 AM, IoT SiteWise returns the first interpolated value on July 2, 2021, at 9 AM, the second interpolated value on July 3, 2021, at 9 AM, and so on. LOCF_INTERPOLATION – Estimates missing data using last observation carried forward interpolation If no da
    /// </summary>
    public required string Type { get; init; }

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
    /// The nanosecond offset converted from startTimeInSeconds.
    /// </summary>
    public int? StartTimeOffsetInNanos { get; init; }

    /// <summary>
    /// The nanosecond offset converted from endTimeInSeconds.
    /// </summary>
    public int? EndTimeOffsetInNanos { get; init; }

    /// <summary>
    /// The token to be used for the next set of paginated results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return for each paginated request. If not specified, the default value is 10.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The query interval for the window, in seconds. IoT SiteWise computes each interpolated value by using data points from the timestamp of each interval, minus the window to the timestamp of each interval plus the window. If not specified, the window ranges between the start time minus the interval and the end time plus the interval. If you specify a value for the intervalWindowInSeconds parameter, the value for the type parameter must be LINEAR_INTERPOLATION. If a data point isn't found during the specified query window, IoT SiteWise won't return an interpolated value for the interval. This indi
    /// </summary>
    public int? IntervalWindowInSeconds { get; init; }
}
