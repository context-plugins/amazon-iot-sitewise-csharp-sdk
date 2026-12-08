using AmazonIotSitewise.Models;

namespace AmazonIotSitewise.Requests.AssetModels;

/// <summary>
/// The inputs of the CreateAssetModel operation.
/// </summary>
public sealed record CreateAssetModelRequest
{
    public AssetModelsRequest? Body { get; init; }
}
