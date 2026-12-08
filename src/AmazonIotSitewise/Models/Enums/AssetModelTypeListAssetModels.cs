using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Enum;

namespace AmazonIotSitewise.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AssetModelTypeListAssetModels>))]
public sealed class AssetModelTypeListAssetModels : OpenStringEnum<AssetModelTypeListAssetModels>
{
    private AssetModelTypeListAssetModels(string value) : base(value)
    {
    }

    public static readonly AssetModelTypeListAssetModels AssetModel = new("ASSET_MODEL");

    public static readonly AssetModelTypeListAssetModels ComponentModel = new("COMPONENT_MODEL");

    public static readonly AssetModelTypeListAssetModels Interface = new("INTERFACE");

    public TResult Match<TResult>(Func<TResult> onAssetModel,
        Func<TResult> onComponentModel,
        Func<TResult> onInterface,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AssetModel => onAssetModel(),
            _ when this == ComponentModel => onComponentModel(),
            _ when this == Interface => onInterface(),
            _ => otherwise(Value)
        };

    public void Match(Action onAssetModel, Action onComponentModel, Action onInterface, Action<string> otherwise)
    {
        if (this == AssetModel) onAssetModel();
        else if (this == ComponentModel) onComponentModel();
        else if (this == Interface) onInterface();
        else otherwise(Value);
    }
}
