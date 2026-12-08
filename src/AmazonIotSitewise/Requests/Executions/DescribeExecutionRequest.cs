namespace AmazonIotSitewise.Requests.Executions;

/// <summary>
/// The inputs of the DescribeExecution operation.
/// </summary>
public sealed record DescribeExecutionRequest
{
    /// <summary>
    /// The ID of the execution.
    /// </summary>
    public required string ExecutionId { get; init; }
}
