using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Enum;

namespace AmazonIotSitewise.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<DatasetTypeListDatasets>))]
public sealed class DatasetTypeListDatasets : OpenStringEnum<DatasetTypeListDatasets>
{
    private DatasetTypeListDatasets(string value) : base(value)
    {
    }

    public static readonly DatasetTypeListDatasets Session = new("SESSION");

    public static readonly DatasetTypeListDatasets Curated = new("CURATED");

    public static readonly DatasetTypeListDatasets External = new("EXTERNAL");

    public TResult Match<TResult>(Func<TResult> onSession,
        Func<TResult> onCurated,
        Func<TResult> onExternal,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Session => onSession(),
            _ when this == Curated => onCurated(),
            _ when this == External => onExternal(),
            _ => otherwise(Value)
        };

    public void Match(Action onSession, Action onCurated, Action onExternal, Action<string> otherwise)
    {
        if (this == Session) onSession();
        else if (this == Curated) onCurated();
        else if (this == External) onExternal();
        else otherwise(Value);
    }
}
