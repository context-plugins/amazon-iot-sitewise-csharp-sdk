using AmazonIotSitewise.Models;

namespace AmazonIotSitewise.Requests.Assets;

/// <summary>
/// The inputs of the CreateAsset operation.
/// </summary>
public sealed record CreateAssetRequest
{
    public AssetsRequest? Body { get; init; }
}
