using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Enum;

namespace AmazonIotSitewise.Models.Enums;

/// <summary>
/// The type of encryption used for the workspace.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EncryptionTypeAwsIoTSiteWiseWorkspacesApi>))]
public sealed class EncryptionTypeAwsIoTSiteWiseWorkspacesApi : OpenStringEnum<EncryptionTypeAwsIoTSiteWiseWorkspacesApi>
{
    private EncryptionTypeAwsIoTSiteWiseWorkspacesApi(string value) : base(value)
    {
    }

    public static readonly EncryptionTypeAwsIoTSiteWiseWorkspacesApi SitewiseDefaultEncryption = new(
        "SITEWISE_DEFAULT_ENCRYPTION");

    public static readonly EncryptionTypeAwsIoTSiteWiseWorkspacesApi KmsBasedEncryption = new("KMS_BASED_ENCRYPTION");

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
