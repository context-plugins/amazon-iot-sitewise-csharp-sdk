using AmazonIotSitewise.Models;

namespace AmazonIotSitewise.Requests.Projects;

/// <summary>
/// The inputs of the UpdateProject operation.
/// </summary>
public sealed record UpdateProjectRequest
{
    /// <summary>
    /// The ID of the project to update.
    /// </summary>
    public required string ProjectId { get; init; }

    public ProjectsRequestUpdateProject? Body { get; init; }
}
