using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Enum;

namespace AmazonIotSitewise.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<FilterListAssetProperties>))]
public sealed class FilterListAssetProperties : OpenStringEnum<FilterListAssetProperties>
{
    private FilterListAssetProperties(string value) : base(value)
    {
    }

    public static readonly FilterListAssetProperties All = new("ALL");

    public static readonly FilterListAssetProperties Base = new("BASE");

    public TResult Match<TResult>(Func<TResult> onAll, Func<TResult> onBase, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == All => onAll(),
            _ when this == Base => onBase(),
            _ => otherwise(Value)
        };

    public void Match(Action onAll, Action onBase, Action<string> otherwise)
    {
        if (this == All) onAll();
        else if (this == Base) onBase();
        else otherwise(Value);
    }
}
