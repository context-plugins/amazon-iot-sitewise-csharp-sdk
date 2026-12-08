using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Models;

namespace AmazonIotSitewise.Models;

public record DashboardsRequestUpdateDashboard
{
    /// <summary>
    /// A new friendly name for the dashboard.
    /// </summary>
    [JsonPropertyName("dashboardName")]
    public required string DashboardName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A new description for the dashboard.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dashboardDescription")]
    public string? DashboardDescription { get; init; }

    /// <summary>
    /// The new dashboard definition, as specified in a JSON literal. IoT SiteWise Monitor (Classic) see Create dashboards (CLI) IoT SiteWise Monitor (AI-aware) see Create dashboards (CLI) in the IoT SiteWise User Guide
    /// </summary>
    [JsonPropertyName("dashboardDefinition")]
    public required string DashboardDefinition
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A unique case-sensitive identifier that you can provide to ensure the idempotency of the request. Don't reuse this client token if a new idempotent request is required.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientToken")]
    public string? ClientToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
