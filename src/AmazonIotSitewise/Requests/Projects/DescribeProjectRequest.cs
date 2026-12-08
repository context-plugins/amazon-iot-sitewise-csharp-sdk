namespace AmazonIotSitewise.Requests.Projects;

/// <summary>
/// The inputs of the DescribeProject operation.
/// </summary>
public sealed record DescribeProjectRequest
{
    /// <summary>
    /// The ID of the project.
    /// </summary>
    public required string ProjectId { get; init; }
}
