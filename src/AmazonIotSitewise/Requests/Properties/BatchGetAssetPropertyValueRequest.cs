using AmazonIotSitewise.Models;

namespace AmazonIotSitewise.Requests.Properties;

/// <summary>
/// The inputs of the BatchGetAssetPropertyValue operation.
/// </summary>
public sealed record BatchGetAssetPropertyValueRequest
{
    public PropertiesBatchLatestRequest? Body { get; init; }
}
