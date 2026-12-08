using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Enum;

namespace AmazonIotSitewise.Models.Enums;

/// <summary>
/// The encryption scheme for the workspace. SITEWISE_DEFAULT_ENCRYPTION encrypts data with the IoT SiteWise default key. KMS_BASED_ENCRYPTION encrypts data with the customer managed KMS key identified by kmsKeyId.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EncryptionTypeWorkspaceEncryptionConfiguration>))]
public sealed class EncryptionTypeWorkspaceEncryptionConfiguration : OpenStringEnum<EncryptionTypeWorkspaceEncryptionConfiguration>
{
    private EncryptionTypeWorkspaceEncryptionConfiguration(string value) : base(value)
    {
    }

    public static readonly EncryptionTypeWorkspaceEncryptionConfiguration SitewiseDefaultEncryption = new(
        "SITEWISE_DEFAULT_ENCRYPTION");

    public static readonly EncryptionTypeWorkspaceEncryptionConfiguration KmsBasedEncryption = new(
        "KMS_BASED_ENCRYPTION");

    public TResult Match<TResult>(Func<TResult> onSitewiseDefaultEncryption,
        Func<TResult> onKmsBasedEncryption,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SitewiseDefaultEncryption => onSitewiseDefaultEncryption(),
            _ when this == KmsBasedEncryption => onKmsBasedEncryption(),
            _ => otherwise(Value)
        };

    public void Match(Action onSitewiseDefaultEncryption, Action onKmsBasedEncryption, Action<string> otherwise)
    {
        if (this == SitewiseDefaultEncryption) onSitewiseDefaultEncryption();
        else if (this == KmsBasedEncryption) onKmsBasedEncryption();
        else otherwise(Value);
    }
}
