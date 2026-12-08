using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Models;
using AmazonIotSitewise.Models.Enums;

namespace AmazonIotSitewise.Models;

public record WorkspaceEncryptionConfigurationInfo
{
    /// <summary>
    /// The type of encryption used for the workspace.
    /// </summary>
    [JsonPropertyName("encryptionType")]
    public required EncryptionTypeAwsIoTSiteWiseWorkspacesApi EncryptionType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The key ARN of the KMS key used for KMS encryption if encryptionType is KMS_BASED_ENCRYPTION.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kmsKeyArn")]
    public string? KmsKeyArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
