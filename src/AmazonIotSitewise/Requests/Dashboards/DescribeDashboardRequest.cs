namespace AmazonIotSitewise.Requests.Dashboards;

/// <summary>
/// The inputs of the DescribeDashboard operation.
/// </summary>
public sealed record DescribeDashboardRequest
{
    /// <summary>
    /// The ID of the dashboard.
    /// </summary>
    public required string DashboardId { get; init; }
}
