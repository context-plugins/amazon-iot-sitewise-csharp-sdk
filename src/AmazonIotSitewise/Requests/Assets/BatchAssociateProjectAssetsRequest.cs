using AmazonIotSitewise.Models;

namespace AmazonIotSitewise.Requests.Assets;

/// <summary>
/// The inputs of the BatchAssociateProjectAssets operation.
/// </summary>
public sealed record BatchAssociateProjectAssetsRequest
{
    /// <summary>
    /// The ID of the project to which to associate the assets.
    /// </summary>
    public required string ProjectId { get; init; }

    public ProjectsAssetsAssociateRequest? Body { get; init; }
}
