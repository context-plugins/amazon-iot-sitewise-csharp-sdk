using AmazonIotSitewise.Models;

namespace AmazonIotSitewise.Requests.Dashboards;

/// <summary>
/// The inputs of the UpdateDashboard operation.
/// </summary>
public sealed record UpdateDashboardRequest
{
    /// <summary>
    /// The ID of the dashboard to update.
    /// </summary>
    public required string DashboardId { get; init; }

    public DashboardsRequestUpdateDashboard? Body { get; init; }
}
