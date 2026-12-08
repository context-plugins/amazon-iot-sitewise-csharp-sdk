using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Enum;

namespace AmazonIotSitewise.Models.Enums;

/// <summary>
/// Storage type that determines I/O performance family and level.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StorageClass>))]
public sealed class StorageClass : OpenStringEnum<StorageClass>
{
    private StorageClass(string value) : base(value)
    {
    }

    public static readonly StorageClass Standard1 = new("STANDARD_1");

    public static readonly StorageClass Standard2 = new("STANDARD_2");

    public static readonly StorageClass Throughput1 = new("THROUGHPUT_1");

    public static readonly StorageClass Throughput2 = new("THROUGHPUT_2");

    public TResult Match<TResult>(Func<TResult> onStandard1,
        Func<TResult> onStandard2,
        Func<TResult> onThroughput1,
        Func<TResult> onThroughput2,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Standard1 => onStandard1(),
            _ when this == Standard2 => onStandard2(),
            _ when this == Throughput1 => onThroughput1(),
            _ when this == Throughput2 => onThroughput2(),
            _ => otherwise(Value)
        };

    public void Match(Action onStandard1,
        Action onStandard2,
        Action onThroughput1,
        Action onThroughput2,
        Action<string> otherwise)
    {
        if (this == Standard1) onStandard1();
        else if (this == Standard2) onStandard2();
        else if (this == Throughput1) onThroughput1();
        else if (this == Throughput2) onThroughput2();
        else otherwise(Value);
    }
}
