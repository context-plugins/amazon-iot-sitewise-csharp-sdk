using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Enum;

namespace AmazonIotSitewise.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TargetResourceType>))]
public sealed class TargetResourceType : OpenStringEnum<TargetResourceType>
{
    private TargetResourceType(string value) : base(value)
    {
    }

    public static readonly TargetResourceType Asset = new("ASSET");

    public static readonly TargetResourceType ComputationModel = new("COMPUTATION_MODEL");

    public TResult Match<TResult>(Func<TResult> onAsset,
        Func<TResult> onComputationModel,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Asset => onAsset(),
            _ when this == ComputationModel => onComputationModel(),
            _ => otherwise(Value)
        };

    public void Match(Action onAsset, Action onComputationModel, Action<string> otherwise)
    {
        if (this == Asset) onAsset();
        else if (this == ComputationModel) onComputationModel();
        else otherwise(Value);
    }
}
