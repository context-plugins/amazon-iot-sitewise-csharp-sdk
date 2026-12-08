using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Enum;

namespace AmazonIotSitewise.Models.Enums;

/// <summary>
/// The completion status of each entry that is associated with the BatchGetAssetPropertyAggregates API.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CompletionStatus>))]
public sealed class CompletionStatus : OpenStringEnum<CompletionStatus>
{
    private CompletionStatus(string value) : base(value)
    {
    }

    public static readonly CompletionStatus Success = new("SUCCESS");

    public static readonly CompletionStatus Error = new("ERROR");

    public TResult Match<TResult>(Func<TResult> onSuccess, Func<TResult> onError, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Success => onSuccess(),
            _ when this == Error => onError(),
            _ => otherwise(Value)
        };

    public void Match(Action onSuccess, Action onError, Action<string> otherwise)
    {
        if (this == Success) onSuccess();
        else if (this == Error) onError();
        else otherwise(Value);
    }
}
