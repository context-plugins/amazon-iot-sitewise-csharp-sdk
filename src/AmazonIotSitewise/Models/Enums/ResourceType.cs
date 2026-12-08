using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Enum;

namespace AmazonIotSitewise.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ResourceType>))]
public sealed class ResourceType : OpenStringEnum<ResourceType>
{
    private ResourceType(string value) : base(value)
    {
    }

    public static readonly ResourceType Portal = new("PORTAL");

    public static readonly ResourceType Project = new("PROJECT");

    public TResult Match<TResult>(Func<TResult> onPortal, Func<TResult> onProject, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Portal => onPortal(),
            _ when this == Project => onProject(),
            _ => otherwise(Value)
        };

    public void Match(Action onPortal, Action onProject, Action<string> otherwise)
    {
        if (this == Portal) onPortal();
        else if (this == Project) onProject();
        else otherwise(Value);
    }
}
