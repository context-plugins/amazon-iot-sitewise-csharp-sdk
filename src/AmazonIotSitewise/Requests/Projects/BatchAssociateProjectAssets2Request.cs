using AmazonIotSitewise.Models;

namespace AmazonIotSitewise.Requests.Projects;

/// <summary>
/// The inputs of the BatchAssociateProjectAssets2 operation.
/// </summary>
public sealed record BatchAssociateProjectAssets2Request
{
    /// <summary>
    /// The ID of the project to which to associate the assets.
    /// </summary>
    public required string ProjectId { get; init; }

    public ProjectsAssetsAssociateRequest? Body { get; init; }
}
