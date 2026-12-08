using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Enum;

namespace AmazonIotSitewise.Models.Enums;

/// <summary>
/// The storage tier that you specified for your data. The storageType parameter can be one of the following values: SITEWISE_DEFAULT_STORAGE – IoT SiteWise saves your data into the hot tier. The hot tier is a service-managed database. MULTI_LAYER_STORAGE – IoT SiteWise saves your data in both the cold tier and the hot tier. The cold tier is a customer-managed Amazon S3 bucket.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StorageType>))]
public sealed class StorageType : OpenStringEnum<StorageType>
{
    private StorageType(string value) : base(value)
    {
    }

    public static readonly StorageType SitewiseDefaultStorage = new("SITEWISE_DEFAULT_STORAGE");

    public static readonly StorageType MultiLayerStorage = new("MULTI_LAYER_STORAGE");

    public TResult Match<TResult>(Func<TResult> onSitewiseDefaultStorage,
        Func<TResult> onMultiLayerStorage,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SitewiseDefaultStorage => onSitewiseDefaultStorage(),
            _ when this == MultiLayerStorage => onMultiLayerStorage(),
            _ => otherwise(Value)
        };

    public void Match(Action onSitewiseDefaultStorage, Action onMultiLayerStorage, Action<string> otherwise)
    {
        if (this == SitewiseDefaultStorage) onSitewiseDefaultStorage();
        else if (this == MultiLayerStorage) onMultiLayerStorage();
        else otherwise(Value);
    }
}
