using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Enum;

namespace AmazonIotSitewise.Models.Enums;

/// <summary>
/// The format of the dataset source associated with the dataset.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SourceFormat>))]
public sealed class SourceFormat : OpenStringEnum<SourceFormat>
{
    private SourceFormat(string value) : base(value)
    {
    }

    public static readonly SourceFormat KnowledgeBase = new("KNOWLEDGE_BASE");

    public static readonly SourceFormat Timeseries = new("TIMESERIES");

    public TResult Match<TResult>(Func<TResult> onKnowledgeBase,
        Func<TResult> onTimeseries,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == KnowledgeBase => onKnowledgeBase(),
            _ when this == Timeseries => onTimeseries(),
            _ => otherwise(Value)
        };

    public void Match(Action onKnowledgeBase, Action onTimeseries, Action<string> otherwise)
    {
        if (this == KnowledgeBase) onKnowledgeBase();
        else if (this == Timeseries) onTimeseries();
        else otherwise(Value);
    }
}
