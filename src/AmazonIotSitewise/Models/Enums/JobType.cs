using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Enum;

namespace AmazonIotSitewise.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<JobType>))]
public sealed class JobType : OpenStringEnum<JobType>
{
    private JobType(string value) : base(value)
    {
    }

    public static readonly JobType EventDetection = new("EVENT_DETECTION");

    public TResult Match<TResult>(Func<TResult> onEventDetection, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == EventDetection => onEventDetection(),
            _ => otherwise(Value)
        };

    public void Match(Action onEventDetection, Action<string> otherwise)
    {
        if (this == EventDetection) onEventDetection();
        else otherwise(Value);
    }
}
