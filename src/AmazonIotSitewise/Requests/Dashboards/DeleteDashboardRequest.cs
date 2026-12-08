namespace AmazonIotSitewise.Requests.Dashboards;

/// <summary>
/// The inputs of the DeleteDashboard operation.
/// </summary>
public sealed record DeleteDashboardRequest
{
    /// <summary>
    /// The ID of the dashboard to delete.
    /// </summary>
    public required string DashboardId { get; init; }

    /// <summary>
    /// A unique case-sensitive identifier that you can provide to ensure the idempotency of the request. Don't reuse this client token if a new idempotent request is required.
    /// </summary>
    public string? ClientToken { get; init; }
}
