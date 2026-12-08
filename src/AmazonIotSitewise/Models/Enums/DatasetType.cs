using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Enum;

namespace AmazonIotSitewise.Models.Enums;

/// <summary>
/// The type of dataset: a session dataset, a curated dataset, or a connection to an external datasource.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DatasetType>))]
public sealed class DatasetType : OpenStringEnum<DatasetType>
{
    private DatasetType(string value) : base(value)
    {
    }

    public static readonly DatasetType Session = new("SESSION");

    public static readonly DatasetType Curated = new("CURATED");

    public static readonly DatasetType External = new("EXTERNAL");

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
