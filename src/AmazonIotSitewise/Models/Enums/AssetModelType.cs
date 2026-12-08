using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Enum;

namespace AmazonIotSitewise.Models.Enums;

/// <summary>
/// The type of asset model. ASSET_MODEL – (default) An asset model that you can use to create assets. Can't be included as a component in another asset model. COMPONENT_MODEL – A reusable component that you can include in the composite models of other asset models. You can't create assets directly from this type of asset model.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AssetModelType>))]
public sealed class AssetModelType : OpenStringEnum<AssetModelType>
{
    private AssetModelType(string value) : base(value)
    {
    }

    public static readonly AssetModelType AssetModel = new("ASSET_MODEL");

    public static readonly AssetModelType ComponentModel = new("COMPONENT_MODEL");

    public static readonly AssetModelType Interface = new("INTERFACE");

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
