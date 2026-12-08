using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Enum;

namespace AmazonIotSitewise.Models.Enums;

/// <summary>
/// The compute location for the given transform property.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ComputeLocation>))]
public sealed class ComputeLocation : OpenStringEnum<ComputeLocation>
{
    private ComputeLocation(string value) : base(value)
    {
    }

    public static readonly ComputeLocation Edge = new("EDGE");

    public static readonly ComputeLocation Cloud = new("CLOUD");

    public TResult Match<TResult>(Func<TResult> onEdge, Func<TResult> onCloud, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Edge => onEdge(),
            _ when this == Cloud => onCloud(),
            _ => otherwise(Value)
        };

    public void Match(Action onEdge, Action onCloud, Action<string> otherwise)
    {
        if (this == Edge) onEdge();
        else if (this == Cloud) onCloud();
        else otherwise(Value);
    }
}
