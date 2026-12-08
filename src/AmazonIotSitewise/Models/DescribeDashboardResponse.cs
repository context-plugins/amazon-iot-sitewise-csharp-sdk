using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Models;

namespace AmazonIotSitewise.Models;

public record DescribeDashboardResponse
{
    /// <summary>
    /// The ID of the dashboard.
    /// </summary>
    [JsonPropertyName("dashboardId")]
    public required string DashboardId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the dashboard, which has the following format. arn:${Partition}:iotsitewise:${Region}:${Account}:dashboard/${DashboardId}
    /// </summary>
    [JsonPropertyName("dashboardArn")]
    public required string DashboardArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the dashboard.
    /// </summary>
    [JsonPropertyName("dashboardName")]
    public required string DashboardName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the project that the dashboard is in.
    /// </summary>
    [JsonPropertyName("projectId")]
    public required string ProjectId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The dashboard's description.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dashboardDescription")]
    public string? DashboardDescription { get; init; }

    /// <summary>
    /// The dashboard's definition JSON literal. For detailed information, see Creating dashboards (CLI) in the IoT SiteWise User Guide.
    /// </summary>
    [JsonPropertyName("dashboardDefinition")]
    public required string DashboardDefinition
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The date the dashboard was created, in Unix epoch time.
    /// </summary>
    [JsonPropertyName("dashboardCreationDate")]
    public required DateTimeOffset DashboardCreationDate { get; init; }

    /// <summary>
    /// The date the dashboard was last updated, in Unix epoch time.
    /// </summary>
    [JsonPropertyName("dashboardLastUpdateDate")]
    public required DateTimeOffset DashboardLastUpdateDate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
