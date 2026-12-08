using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Enum;

namespace AmazonIotSitewise.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ExportDataType>))]
public sealed class ExportDataType : OpenStringEnum<ExportDataType>
{
    private ExportDataType(string value) : base(value)
    {
    }

    public static readonly ExportDataType Video = new("VIDEO");

    public static readonly ExportDataType Telemetry = new("TELEMETRY");

    public static readonly ExportDataType Annotation = new("ANNOTATION");

    public TResult Match<TResult>(Func<TResult> onVideo,
        Func<TResult> onTelemetry,
        Func<TResult> onAnnotation,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Video => onVideo(),
            _ when this == Telemetry => onTelemetry(),
            _ when this == Annotation => onAnnotation(),
            _ => otherwise(Value)
        };

    public void Match(Action onVideo, Action onTelemetry, Action onAnnotation, Action<string> otherwise)
    {
        if (this == Video) onVideo();
        else if (this == Telemetry) onTelemetry();
        else if (this == Annotation) onAnnotation();
        else otherwise(Value);
    }
}
