using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Enum;

namespace AmazonIotSitewise.Models.Enums;

/// <summary>
/// The compute location for the given metric property.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ComputeLocationMetricProcessingConfig>))]
public sealed class ComputeLocationMetricProcessingConfig : OpenStringEnum<ComputeLocationMetricProcessingConfig>
{
    private ComputeLocationMetricProcessingConfig(string value) : base(value)
    {
    }

    public static readonly ComputeLocationMetricProcessingConfig Edge = new("EDGE");

    public static readonly ComputeLocationMetricProcessingConfig Cloud = new("CLOUD");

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
