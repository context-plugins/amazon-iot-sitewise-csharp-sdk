using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Enum;

namespace AmazonIotSitewise.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<FilterAwsIoTSiteWiseAssetsApi>))]
public sealed class FilterAwsIoTSiteWiseAssetsApi : OpenStringEnum<FilterAwsIoTSiteWiseAssetsApi>
{
    private FilterAwsIoTSiteWiseAssetsApi(string value) : base(value)
    {
    }

    public static readonly FilterAwsIoTSiteWiseAssetsApi All = new("ALL");

    public static readonly FilterAwsIoTSiteWiseAssetsApi TopLevel = new("TOP_LEVEL");

    public TResult Match<TResult>(Func<TResult> onAll, Func<TResult> onTopLevel, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == All => onAll(),
            _ when this == TopLevel => onTopLevel(),
            _ => otherwise(Value)
        };

    public void Match(Action onAll, Action onTopLevel, Action<string> otherwise)
    {
        if (this == All) onAll();
        else if (this == TopLevel) onTopLevel();
        else otherwise(Value);
    }
}
