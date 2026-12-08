using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Enum;

namespace AmazonIotSitewise.Models.Enums;

/// <summary>
/// The processing type for compute resources.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ProcessingType>))]
public sealed class ProcessingType : OpenStringEnum<ProcessingType>
{
    private ProcessingType(string value) : base(value)
    {
    }

    public static readonly ProcessingType GenericComputeProcessing = new("GENERIC_COMPUTE_PROCESSING");

    public static readonly ProcessingType HardwareAcceleratedProcessing = new("HARDWARE_ACCELERATED_PROCESSING");

    public TResult Match<TResult>(Func<TResult> onGenericComputeProcessing,
        Func<TResult> onHardwareAcceleratedProcessing,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GenericComputeProcessing => onGenericComputeProcessing(),
            _ when this == HardwareAcceleratedProcessing => onHardwareAcceleratedProcessing(),
            _ => otherwise(Value)
        };

    public void Match(Action onGenericComputeProcessing,
        Action onHardwareAcceleratedProcessing,
        Action<string> otherwise)
    {
        if (this == GenericComputeProcessing) onGenericComputeProcessing();
        else if (this == HardwareAcceleratedProcessing) onHardwareAcceleratedProcessing();
        else otherwise(Value);
    }
}
