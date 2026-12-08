using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Models;
using AmazonIotSitewise.Models.Enums;

namespace AmazonIotSitewise.Models;

public record DescribeDefaultEncryptionConfigurationResponse
{
    /// <summary>
    /// The type of encryption used for the encryption configuration.
    /// </summary>
    [JsonPropertyName("encryptionType")]
    public required EncryptionType EncryptionType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The key ARN of the customer managed key used for KMS encryption if you use KMS_BASED_ENCRYPTION.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kmsKeyArn")]
    public string? KmsKeyArn { get; init; }

    [JsonPropertyName("configurationStatus")]
    public required ConfigurationStatus ConfigurationStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
