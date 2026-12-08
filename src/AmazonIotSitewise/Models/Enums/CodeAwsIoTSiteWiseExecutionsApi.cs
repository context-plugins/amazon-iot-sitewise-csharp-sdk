using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Enum;

namespace AmazonIotSitewise.Models.Enums;

/// <summary>
/// Classification of the failure.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CodeAwsIoTSiteWiseExecutionsApi>))]
public sealed class CodeAwsIoTSiteWiseExecutionsApi : OpenStringEnum<CodeAwsIoTSiteWiseExecutionsApi>
{
    private CodeAwsIoTSiteWiseExecutionsApi(string value) : base(value)
    {
    }

    public static readonly CodeAwsIoTSiteWiseExecutionsApi ValidationError = new("VALIDATION_ERROR");

    public static readonly CodeAwsIoTSiteWiseExecutionsApi InternalFailure = new("INTERNAL_FAILURE");

    public static readonly CodeAwsIoTSiteWiseExecutionsApi ExecutionError = new("EXECUTION_ERROR");

    public static readonly CodeAwsIoTSiteWiseExecutionsApi TimedOut = new("TIMED_OUT");

    public TResult Match<TResult>(Func<TResult> onValidationError,
        Func<TResult> onInternalFailure,
        Func<TResult> onExecutionError,
        Func<TResult> onTimedOut,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ValidationError => onValidationError(),
            _ when this == InternalFailure => onInternalFailure(),
            _ when this == ExecutionError => onExecutionError(),
            _ when this == TimedOut => onTimedOut(),
            _ => otherwise(Value)
        };

    public void Match(Action onValidationError,
        Action onInternalFailure,
        Action onExecutionError,
        Action onTimedOut,
        Action<string> otherwise)
    {
        if (this == ValidationError) onValidationError();
        else if (this == InternalFailure) onInternalFailure();
        else if (this == ExecutionError) onExecutionError();
        else if (this == TimedOut) onTimedOut();
        else otherwise(Value);
    }
}
