using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Enum;

namespace AmazonIotSitewise.Models.Enums;

/// <summary>
/// The error code.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Code>))]
public sealed class Code : OpenStringEnum<Code>
{
    private Code(string value) : base(value)
    {
    }

    public static readonly Code ValidationError = new("VALIDATION_ERROR");

    public static readonly Code InternalFailure = new("INTERNAL_FAILURE");

    public TResult Match<TResult>(Func<TResult> onValidationError,
        Func<TResult> onInternalFailure,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ValidationError => onValidationError(),
            _ when this == InternalFailure => onInternalFailure(),
            _ => otherwise(Value)
        };

    public void Match(Action onValidationError, Action onInternalFailure, Action<string> otherwise)
    {
        if (this == ValidationError) onValidationError();
        else if (this == InternalFailure) onInternalFailure();
        else otherwise(Value);
    }
}
