using AmazonIotSitewise.Models;

namespace AmazonIotSitewise.Requests.Properties;

/// <summary>
/// The inputs of the BatchGetAssetPropertyValueHistory operation.
/// </summary>
public sealed record BatchGetAssetPropertyValueHistoryRequest
{
    public PropertiesBatchHistoryRequest? Body { get; init; }
}
