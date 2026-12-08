using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Enum;

namespace AmazonIotSitewise.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<IdentityType>))]
public sealed class IdentityType : OpenStringEnum<IdentityType>
{
    private IdentityType(string value) : base(value)
    {
    }

    public static readonly IdentityType User = new("USER");

    public static readonly IdentityType Group = new("GROUP");

    public static readonly IdentityType Iam = new("IAM");

    public TResult Match<TResult>(Func<TResult> onUser,
        Func<TResult> onGroup,
        Func<TResult> onIam,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == User => onUser(),
            _ when this == Group => onGroup(),
            _ when this == Iam => onIam(),
            _ => otherwise(Value)
        };

    public void Match(Action onUser, Action onGroup, Action onIam, Action<string> otherwise)
    {
        if (this == User) onUser();
        else if (this == Group) onGroup();
        else if (this == Iam) onIam();
        else otherwise(Value);
    }
}
