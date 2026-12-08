using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Enum;

namespace AmazonIotSitewise.Models.Enums;

/// <summary>
/// The error code for the failed association.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ErrorCode>))]
public sealed class ErrorCode : OpenStringEnum<ErrorCode>
{
    private ErrorCode(string value) : base(value)
    {
    }

    public static readonly ErrorCode InternalFailure = new("INTERNAL_FAILURE");

    public static readonly ErrorCode ValidationError = new("VALIDATION_ERROR");

    public static readonly ErrorCode ResourceNotFound = new("RESOURCE_NOT_FOUND");

    public static readonly ErrorCode LimitExceeded = new("LIMIT_EXCEEDED");

    public static readonly ErrorCode ConflictingOperation = new("CONFLICTING_OPERATION");

    public TResult Match<TResult>(Func<TResult> onInternalFailure,
        Func<TResult> onValidationError,
        Func<TResult> onResourceNotFound,
        Func<TResult> onLimitExceeded,
        Func<TResult> onConflictingOperation,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InternalFailure => onInternalFailure(),
            _ when this == ValidationError => onValidationError(),
            _ when this == ResourceNotFound => onResourceNotFound(),
            _ when this == LimitExceeded => onLimitExceeded(),
            _ when this == ConflictingOperation => onConflictingOperation(),
            _ => otherwise(Value)
        };

    public void Match(Action onInternalFailure,
        Action onValidationError,
        Action onResourceNotFound,
        Action onLimitExceeded,
        Action onConflictingOperation,
        Action<string> otherwise)
    {
        if (this == InternalFailure) onInternalFailure();
        else if (this == ValidationError) onValidationError();
        else if (this == ResourceNotFound) onResourceNotFound();
        else if (this == LimitExceeded) onLimitExceeded();
        else if (this == ConflictingOperation) onConflictingOperation();
        else otherwise(Value);
    }
}
