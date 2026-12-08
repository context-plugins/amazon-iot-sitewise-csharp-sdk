using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Enum;

namespace AmazonIotSitewise.Models.Enums;

/// <summary>
/// The data type of the property.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DataTypeAssetModelPropertySummary>))]
public sealed class DataTypeAssetModelPropertySummary : OpenStringEnum<DataTypeAssetModelPropertySummary>
{
    private DataTypeAssetModelPropertySummary(string value) : base(value)
    {
    }

    public static readonly DataTypeAssetModelPropertySummary String = new("STRING");

    public static readonly DataTypeAssetModelPropertySummary Integer = new("INTEGER");

    public static readonly DataTypeAssetModelPropertySummary Double = new("DOUBLE");

    public static readonly DataTypeAssetModelPropertySummary Boolean = new("BOOLEAN");

    public static readonly DataTypeAssetModelPropertySummary Struct = new("STRUCT");

    public static readonly DataTypeAssetModelPropertySummary Video = new("VIDEO");

    public static readonly DataTypeAssetModelPropertySummary Annotation = new("ANNOTATION");

    public static readonly DataTypeAssetModelPropertySummary Json = new("JSON");

    public TResult Match<TResult>(Func<TResult> onString,
        Func<TResult> onInteger,
        Func<TResult> onDouble,
        Func<TResult> onBoolean,
        Func<TResult> onStruct,
        Func<TResult> onVideo,
        Func<TResult> onAnnotation,
        Func<TResult> onJson,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == String => onString(),
            _ when this == Integer => onInteger(),
            _ when this == Double => onDouble(),
            _ when this == Boolean => onBoolean(),
            _ when this == Struct => onStruct(),
            _ when this == Video => onVideo(),
            _ when this == Annotation => onAnnotation(),
            _ when this == Json => onJson(),
            _ => otherwise(Value)
        };

    public void Match(Action onString,
        Action onInteger,
        Action onDouble,
        Action onBoolean,
        Action onStruct,
        Action onVideo,
        Action onAnnotation,
        Action onJson,
        Action<string> otherwise)
    {
        if (this == String) onString();
        else if (this == Integer) onInteger();
        else if (this == Double) onDouble();
        else if (this == Boolean) onBoolean();
        else if (this == Struct) onStruct();
        else if (this == Video) onVideo();
        else if (this == Annotation) onAnnotation();
        else if (this == Json) onJson();
        else otherwise(Value);
    }
}
