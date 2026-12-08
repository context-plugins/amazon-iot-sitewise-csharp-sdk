using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Enum;

namespace AmazonIotSitewise.Models.Enums;

/// <summary>
/// The chronological sorting order of the requested information. Default: ASCENDING
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TimeOrdering>))]
public sealed class TimeOrdering : OpenStringEnum<TimeOrdering>
{
    private TimeOrdering(string value) : base(value)
    {
    }

    public static readonly TimeOrdering Ascending = new("ASCENDING");

    public static readonly TimeOrdering Descending = new("DESCENDING");

    public TResult Match<TResult>(Func<TResult> onAscending,
        Func<TResult> onDescending,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ascending => onAscending(),
            _ when this == Descending => onDescending(),
            _ => otherwise(Value)
        };

    public void Match(Action onAscending, Action onDescending, Action<string> otherwise)
    {
        if (this == Ascending) onAscending();
        else if (this == Descending) onDescending();
        else otherwise(Value);
    }
}
