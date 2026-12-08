using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Enum;

namespace AmazonIotSitewise.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TraversalDirection>))]
public sealed class TraversalDirection : OpenStringEnum<TraversalDirection>
{
    private TraversalDirection(string value) : base(value)
    {
    }

    public static readonly TraversalDirection Parent = new("PARENT");

    public static readonly TraversalDirection Child = new("CHILD");

    public TResult Match<TResult>(Func<TResult> onParent, Func<TResult> onChild, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Parent => onParent(),
            _ when this == Child => onChild(),
            _ => otherwise(Value)
        };

    public void Match(Action onParent, Action onChild, Action<string> otherwise)
    {
        if (this == Parent) onParent();
        else if (this == Child) onChild();
        else otherwise(Value);
    }
}
