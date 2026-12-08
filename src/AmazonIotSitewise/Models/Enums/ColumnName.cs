using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Enum;

namespace AmazonIotSitewise.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ColumnName>))]
public sealed class ColumnName : OpenStringEnum<ColumnName>
{
    private ColumnName(string value) : base(value)
    {
    }

    public static readonly ColumnName Alias = new("ALIAS");

    public static readonly ColumnName AssetId = new("ASSET_ID");

    public static readonly ColumnName PropertyId = new("PROPERTY_ID");

    public static readonly ColumnName DataType = new("DATA_TYPE");

    public static readonly ColumnName TimestampSeconds = new("TIMESTAMP_SECONDS");

    public static readonly ColumnName TimestampNanoOffset = new("TIMESTAMP_NANO_OFFSET");

    public static readonly ColumnName Quality = new("QUALITY");

    public static readonly ColumnName ValueMember = new("VALUE");

    public TResult Match<TResult>(Func<TResult> onAlias,
        Func<TResult> onAssetId,
        Func<TResult> onPropertyId,
        Func<TResult> onDataType,
        Func<TResult> onTimestampSeconds,
        Func<TResult> onTimestampNanoOffset,
        Func<TResult> onQuality,
        Func<TResult> onValueMember,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Alias => onAlias(),
            _ when this == AssetId => onAssetId(),
            _ when this == PropertyId => onPropertyId(),
            _ when this == DataType => onDataType(),
            _ when this == TimestampSeconds => onTimestampSeconds(),
            _ when this == TimestampNanoOffset => onTimestampNanoOffset(),
            _ when this == Quality => onQuality(),
            _ when this == ValueMember => onValueMember(),
            _ => otherwise(Value)
        };

    public void Match(Action onAlias,
        Action onAssetId,
        Action onPropertyId,
        Action onDataType,
        Action onTimestampSeconds,
        Action onTimestampNanoOffset,
        Action onQuality,
        Action onValueMember,
        Action<string> otherwise)
    {
        if (this == Alias) onAlias();
        else if (this == AssetId) onAssetId();
        else if (this == PropertyId) onPropertyId();
        else if (this == DataType) onDataType();
        else if (this == TimestampSeconds) onTimestampSeconds();
        else if (this == TimestampNanoOffset) onTimestampNanoOffset();
        else if (this == Quality) onQuality();
        else if (this == ValueMember) onValueMember();
        else otherwise(Value);
    }
}
