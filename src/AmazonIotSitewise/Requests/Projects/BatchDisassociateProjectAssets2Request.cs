using AmazonIotSitewise.Models;

namespace AmazonIotSitewise.Requests.Projects;

/// <summary>
/// The inputs of the BatchDisassociateProjectAssets2 operation.
/// </summary>
public sealed record BatchDisassociateProjectAssets2Request
{
    /// <summary>
    /// The ID of the project from which to disassociate the assets.
    /// </summary>
    public required string ProjectId { get; init; }

    public ProjectsAssetsDisassociateRequest? Body { get; init; }
}
