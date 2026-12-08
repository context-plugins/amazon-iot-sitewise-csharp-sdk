using AmazonIotSitewise.Models;

namespace AmazonIotSitewise.Requests.ConfigurationApi;

/// <summary>
/// The inputs of the PutStorageConfiguration operation.
/// </summary>
public sealed record PutStorageConfigurationRequest
{
    public ConfigurationAccountStorageRequest? Body { get; init; }
}
