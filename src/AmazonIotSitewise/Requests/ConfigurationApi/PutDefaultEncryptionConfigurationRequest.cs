using AmazonIotSitewise.Models;

namespace AmazonIotSitewise.Requests.ConfigurationApi;

/// <summary>
/// The inputs of the PutDefaultEncryptionConfiguration operation.
/// </summary>
public sealed record PutDefaultEncryptionConfigurationRequest
{
    public ConfigurationAccountEncryptionRequest? Body { get; init; }
}
