using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Enum;

namespace AmazonIotSitewise.Models.Enums;

/// <summary>
/// The error code.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CodeAwsIoTSiteWisePortalsApi>))]
public sealed class CodeAwsIoTSiteWisePortalsApi : OpenStringEnum<CodeAwsIoTSiteWisePortalsApi>
{
    private CodeAwsIoTSiteWisePortalsApi(string value) : base(value)
    {
    }

    public static readonly CodeAwsIoTSiteWisePortalsApi InternalFailure = new("INTERNAL_FAILURE");

    public static readonly CodeAwsIoTSiteWisePortalsApi ValidationError = new("VALIDATION_ERROR");

    public static readonly CodeAwsIoTSiteWisePortalsApi LimitExceeded = new("LIMIT_EXCEEDED");

    public TResult Match<TResult>(Func<TResult> onInternalFailure,
        Func<TResult> onValidationError,
        Func<TResult> onLimitExceeded,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InternalFailure => onInternalFailure(),
            _ when this == ValidationError => onValidationError(),
            _ when this == LimitExceeded => onLimitExceeded(),
            _ => otherwise(Value)
        };

    public void Match(Action onInternalFailure,
        Action onValidationError,
        Action onLimitExceeded,
        Action<string> otherwise)
    {
        if (this == InternalFailure) onInternalFailure();
        else if (this == ValidationError) onValidationError();
        else if (this == LimitExceeded) onLimitExceeded();
        else otherwise(Value);
    }
}
