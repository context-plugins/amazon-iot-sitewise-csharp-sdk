using AmazonIotSitewise.Models;

namespace AmazonIotSitewise.Requests.Assets;

/// <summary>
/// The inputs of the BatchDisassociateProjectAssets operation.
/// </summary>
public sealed record BatchDisassociateProjectAssetsRequest
{
    /// <summary>
    /// The ID of the project from which to disassociate the assets.
    /// </summary>
    public required string ProjectId { get; init; }

    public ProjectsAssetsDisassociateRequest? Body { get; init; }
}
