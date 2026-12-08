namespace AmazonIotSitewise.Requests.Actions;

/// <summary>
/// The inputs of the DescribeAction operation.
/// </summary>
public sealed record DescribeActionRequest
{
    /// <summary>
    /// The ID of the action.
    /// </summary>
    public required string ActionId { get; init; }
}
