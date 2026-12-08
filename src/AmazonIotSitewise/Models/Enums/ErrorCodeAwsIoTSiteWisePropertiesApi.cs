using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Enum;

namespace AmazonIotSitewise.Models.Enums;

/// <summary>
/// The error code.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ErrorCodeAwsIoTSiteWisePropertiesApi>))]
public sealed class ErrorCodeAwsIoTSiteWisePropertiesApi : OpenStringEnum<ErrorCodeAwsIoTSiteWisePropertiesApi>
{
    private ErrorCodeAwsIoTSiteWisePropertiesApi(string value) : base(value)
    {
    }

    public static readonly ErrorCodeAwsIoTSiteWisePropertiesApi ResourceNotFoundException = new(
        "ResourceNotFoundException");

    public static readonly ErrorCodeAwsIoTSiteWisePropertiesApi InvalidRequestException = new(
        "InvalidRequestException");

    public static readonly ErrorCodeAwsIoTSiteWisePropertiesApi AccessDeniedException = new("AccessDeniedException");

    public TResult Match<TResult>(Func<TResult> onResourceNotFoundException,
        Func<TResult> onInvalidRequestException,
        Func<TResult> onAccessDeniedException,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ResourceNotFoundException => onResourceNotFoundException(),
            _ when this == InvalidRequestException => onInvalidRequestException(),
            _ when this == AccessDeniedException => onAccessDeniedException(),
            _ => otherwise(Value)
        };

    public void Match(Action onResourceNotFoundException,
        Action onInvalidRequestException,
        Action onAccessDeniedException,
        Action<string> otherwise)
    {
        if (this == ResourceNotFoundException) onResourceNotFoundException();
        else if (this == InvalidRequestException) onInvalidRequestException();
        else if (this == AccessDeniedException) onAccessDeniedException();
        else otherwise(Value);
    }
}
