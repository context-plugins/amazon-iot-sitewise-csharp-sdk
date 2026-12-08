using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Enum;

namespace AmazonIotSitewise.Models.Enums;

/// <summary>
/// The type of encryption used for the encryption configuration.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EncryptionType>))]
public sealed class EncryptionType : OpenStringEnum<EncryptionType>
{
    private EncryptionType(string value) : base(value)
    {
    }

    public static readonly EncryptionType SitewiseDefaultEncryption = new("SITEWISE_DEFAULT_ENCRYPTION");

    public static readonly EncryptionType KmsBasedEncryption = new("KMS_BASED_ENCRYPTION");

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
