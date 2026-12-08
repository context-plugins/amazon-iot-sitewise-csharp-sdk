using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Enum;

namespace AmazonIotSitewise.Models.Enums;

/// <summary>
/// The initial status of the search. A newly started search is QUEUED.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusStartSearchResponse>))]
public sealed class StatusStartSearchResponse : OpenStringEnum<StatusStartSearchResponse>
{
    private StatusStartSearchResponse(string value) : base(value)
    {
    }

    public static readonly StatusStartSearchResponse Queued = new("QUEUED");

    public static readonly StatusStartSearchResponse Running = new("RUNNING");

    public static readonly StatusStartSearchResponse Succeeded = new("SUCCEEDED");

    public static readonly StatusStartSearchResponse Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onQueued,
        Func<TResult> onRunning,
        Func<TResult> onSucceeded,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Queued => onQueued(),
            _ when this == Running => onRunning(),
            _ when this == Succeeded => onSucceeded(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onQueued, Action onRunning, Action onSucceeded, Action onFailed, Action<string> otherwise)
    {
        if (this == Queued) onQueued();
        else if (this == Running) onRunning();
        else if (this == Succeeded) onSucceeded();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
