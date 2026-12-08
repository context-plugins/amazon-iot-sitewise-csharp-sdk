using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Enum;

namespace AmazonIotSitewise.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ResolveToResourceType>))]
public sealed class ResolveToResourceType : OpenStringEnum<ResolveToResourceType>
{
    private ResolveToResourceType(string value) : base(value)
    {
    }

    public static readonly ResolveToResourceType Asset = new("ASSET");

    public TResult Match<TResult>(Func<TResult> onAsset, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Asset => onAsset(),
            _ => otherwise(Value)
        };

    public void Match(Action onAsset, Action<string> otherwise)
    {
        if (this == Asset) onAsset();
        else otherwise(Value);
    }
}
