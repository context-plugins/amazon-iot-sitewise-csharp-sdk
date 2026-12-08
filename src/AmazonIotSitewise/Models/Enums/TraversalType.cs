using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Enum;

namespace AmazonIotSitewise.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TraversalType>))]
public sealed class TraversalType : OpenStringEnum<TraversalType>
{
    private TraversalType(string value) : base(value)
    {
    }

    public static readonly TraversalType PathToRoot = new("PATH_TO_ROOT");

    public TResult Match<TResult>(Func<TResult> onPathToRoot, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PathToRoot => onPathToRoot(),
            _ => otherwise(Value)
        };

    public void Match(Action onPathToRoot, Action<string> otherwise)
    {
        if (this == PathToRoot) onPathToRoot();
        else otherwise(Value);
    }
}
