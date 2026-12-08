using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Models;
using AmazonIotSitewise.Models.Enums;

namespace AmazonIotSitewise.Models;

public record DescribeTimeSeriesResponse
{
    /// <summary>
    /// The ID of the asset in which the asset property was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("assetId")]
    public string? AssetId { get; init; }

    /// <summary>
    /// The ID of the asset property, in UUID format.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("propertyId")]
    public string? PropertyId { get; init; }

    /// <summary>
    /// The alias that identifies the time series.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("alias")]
    public string? Alias { get; init; }

    /// <summary>
    /// The ID of the time series.
    /// </summary>
    [JsonPropertyName("timeSeriesId")]
    public required string TimeSeriesId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The data type of the time series. If you specify STRUCT, you must also specify dataTypeSpec to identify the type of the structure for this time series.
    /// </summary>
    [JsonPropertyName("dataType")]
    public required DataTypeAwsIoTSiteWiseTimeSeriesApi DataType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The data type of the structure for this time series. This parameter is required for time series that have the STRUCT data type. The options for this parameter depend on the type of the composite model in which you created the asset property that is associated with your time series. Use AWS/ALARM_STATE for alarm state in alarm composite models.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dataTypeSpec")]
    public string? DataTypeSpec { get; init; }

    /// <summary>
    /// The date that the time series was created, in Unix epoch time.
    /// </summary>
    [JsonPropertyName("timeSeriesCreationDate")]
    public required DateTimeOffset TimeSeriesCreationDate { get; init; }

    /// <summary>
    /// The date that the time series was last updated, in Unix epoch time.
    /// </summary>
    [JsonPropertyName("timeSeriesLastUpdateDate")]
    public required DateTimeOffset TimeSeriesLastUpdateDate { get; init; }

    /// <summary>
    /// The ARN of the time series, which has the following format. arn:${Partition}:iotsitewise:${Region}:${Account}:time-series/${TimeSeriesId}
    /// </summary>
    [JsonPropertyName("timeSeriesArn")]
    public required string TimeSeriesArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the workspace.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("workspaceName")]
    public string? WorkspaceName { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
