using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Enum;

namespace AmazonIotSitewise.Models.Enums;

/// <summary>
/// The search strategy used for the search.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SearchType>))]
public sealed class SearchType : OpenStringEnum<SearchType>
{
    private SearchType(string value) : base(value)
    {
    }

    public static readonly SearchType Deep = new("DEEP");

    public static readonly SearchType Quick = new("QUICK");

    public TResult Match<TResult>(Func<TResult> onDeep, Func<TResult> onQuick, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Deep => onDeep(),
            _ when this == Quick => onQuick(),
            _ => otherwise(Value)
        };

    public void Match(Action onDeep, Action onQuick, Action<string> otherwise)
    {
        if (this == Deep) onDeep();
        else if (this == Quick) onQuick();
        else otherwise(Value);
    }
}
