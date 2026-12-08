using AmazonIotSitewise.Models;

namespace AmazonIotSitewise.Requests.Properties;

/// <summary>
/// The inputs of the BatchPutAssetPropertyValue operation.
/// </summary>
public sealed record BatchPutAssetPropertyValueRequest
{
    public PropertiesRequest? Body { get; init; }
}
