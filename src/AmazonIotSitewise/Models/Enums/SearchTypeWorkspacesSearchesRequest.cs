using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Enum;

namespace AmazonIotSitewise.Models.Enums;

/// <summary>
/// The search strategy to use. Defaults to QUICK when omitted.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SearchTypeWorkspacesSearchesRequest>))]
public sealed class SearchTypeWorkspacesSearchesRequest : OpenStringEnum<SearchTypeWorkspacesSearchesRequest>
{
    private SearchTypeWorkspacesSearchesRequest(string value) : base(value)
    {
    }

    public static readonly SearchTypeWorkspacesSearchesRequest Deep = new("DEEP");

    public static readonly SearchTypeWorkspacesSearchesRequest Quick = new("QUICK");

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
