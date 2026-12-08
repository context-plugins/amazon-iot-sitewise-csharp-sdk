using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Enum;

namespace AmazonIotSitewise.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ComputationModelType>))]
public sealed class ComputationModelType : OpenStringEnum<ComputationModelType>
{
    private ComputationModelType(string value) : base(value)
    {
    }

    public static readonly ComputationModelType AnomalyDetection = new("ANOMALY_DETECTION");

    public TResult Match<TResult>(Func<TResult> onAnomalyDetection, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AnomalyDetection => onAnomalyDetection(),
            _ => otherwise(Value)
        };

    public void Match(Action onAnomalyDetection, Action<string> otherwise)
    {
        if (this == AnomalyDetection) onAnomalyDetection();
        else otherwise(Value);
    }
}
