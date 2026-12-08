using AmazonIotSitewise.Models;

namespace AmazonIotSitewise.Requests.Properties;

/// <summary>
/// The inputs of the BatchGetAssetPropertyAggregates operation.
/// </summary>
public sealed record BatchGetAssetPropertyAggregatesRequest
{
    public PropertiesBatchAggregatesRequest? Body { get; init; }
}
