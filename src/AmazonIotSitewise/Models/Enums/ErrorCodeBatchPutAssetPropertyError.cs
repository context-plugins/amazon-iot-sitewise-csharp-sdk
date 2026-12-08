using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Enum;

namespace AmazonIotSitewise.Models.Enums;

/// <summary>
/// The error code.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ErrorCodeBatchPutAssetPropertyError>))]
public sealed class ErrorCodeBatchPutAssetPropertyError : OpenStringEnum<ErrorCodeBatchPutAssetPropertyError>
{
    private ErrorCodeBatchPutAssetPropertyError(string value) : base(value)
    {
    }

    public static readonly ErrorCodeBatchPutAssetPropertyError ResourceNotFoundException = new(
        "ResourceNotFoundException");

    public static readonly ErrorCodeBatchPutAssetPropertyError InvalidRequestException = new("InvalidRequestException");

    public static readonly ErrorCodeBatchPutAssetPropertyError InternalFailureException = new(
        "InternalFailureException");

    public static readonly ErrorCodeBatchPutAssetPropertyError ServiceUnavailableException = new(
        "ServiceUnavailableException");

    public static readonly ErrorCodeBatchPutAssetPropertyError ThrottlingException = new("ThrottlingException");

    public static readonly ErrorCodeBatchPutAssetPropertyError LimitExceededException = new("LimitExceededException");

    public static readonly ErrorCodeBatchPutAssetPropertyError ConflictingOperationException = new(
        "ConflictingOperationException");

    public static readonly ErrorCodeBatchPutAssetPropertyError TimestampOutOfRangeException = new(
        "TimestampOutOfRangeException");

    public static readonly ErrorCodeBatchPutAssetPropertyError AccessDeniedException = new("AccessDeniedException");

    public TResult Match<TResult>(Func<TResult> onResourceNotFoundException,
        Func<TResult> onInvalidRequestException,
        Func<TResult> onInternalFailureException,
        Func<TResult> onServiceUnavailableException,
        Func<TResult> onThrottlingException,
        Func<TResult> onLimitExceededException,
        Func<TResult> onConflictingOperationException,
        Func<TResult> onTimestampOutOfRangeException,
        Func<TResult> onAccessDeniedException,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ResourceNotFoundException => onResourceNotFoundException(),
            _ when this == InvalidRequestException => onInvalidRequestException(),
            _ when this == InternalFailureException => onInternalFailureException(),
            _ when this == ServiceUnavailableException => onServiceUnavailableException(),
            _ when this == ThrottlingException => onThrottlingException(),
            _ when this == LimitExceededException => onLimitExceededException(),
            _ when this == ConflictingOperationException => onConflictingOperationException(),
            _ when this == TimestampOutOfRangeException => onTimestampOutOfRangeException(),
            _ when this == AccessDeniedException => onAccessDeniedException(),
            _ => otherwise(Value)
        };

    public void Match(Action onResourceNotFoundException,
        Action onInvalidRequestException,
        Action onInternalFailureException,
        Action onServiceUnavailableException,
        Action onThrottlingException,
        Action onLimitExceededException,
        Action onConflictingOperationException,
        Action onTimestampOutOfRangeException,
        Action onAccessDeniedException,
        Action<string> otherwise)
    {
        if (this == ResourceNotFoundException) onResourceNotFoundException();
        else if (this == InvalidRequestException) onInvalidRequestException();
        else if (this == InternalFailureException) onInternalFailureException();
        else if (this == ServiceUnavailableException) onServiceUnavailableException();
        else if (this == ThrottlingException) onThrottlingException();
        else if (this == LimitExceededException) onLimitExceededException();
        else if (this == ConflictingOperationException) onConflictingOperationException();
        else if (this == TimestampOutOfRangeException) onTimestampOutOfRangeException();
        else if (this == AccessDeniedException) onAccessDeniedException();
        else otherwise(Value);
    }
}
