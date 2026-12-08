using AmazonIotSitewise.Models;

namespace AmazonIotSitewise.Requests.Queries;

/// <summary>
/// The inputs of the ExecuteQuery operation.
/// </summary>
public sealed record ExecuteQueryRequest
{
    public QueriesExecutionRequest? Body { get; init; }
}
