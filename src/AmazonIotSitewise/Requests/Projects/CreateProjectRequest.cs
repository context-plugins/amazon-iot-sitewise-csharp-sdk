using AmazonIotSitewise.Models;

namespace AmazonIotSitewise.Requests.Projects;

/// <summary>
/// The inputs of the CreateProject operation.
/// </summary>
public sealed record CreateProjectRequest
{
    public ProjectsRequest? Body { get; init; }
}
