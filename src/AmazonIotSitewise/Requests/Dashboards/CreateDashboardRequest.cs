using AmazonIotSitewise.Models;

namespace AmazonIotSitewise.Requests.Dashboards;

/// <summary>
/// The inputs of the CreateDashboard operation.
/// </summary>
public sealed record CreateDashboardRequest
{
    public DashboardsRequest? Body { get; init; }
}
