using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Enum;

namespace AmazonIotSitewise.Models.Enums;

/// <summary>
/// The error code.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CodeDetailedError>))]
public sealed class CodeDetailedError : OpenStringEnum<CodeDetailedError>
{
    private CodeDetailedError(string value) : base(value)
    {
    }

    public static readonly CodeDetailedError IncompatibleComputeLocation = new("INCOMPATIBLE_COMPUTE_LOCATION");

    public static readonly CodeDetailedError IncompatibleForwardingConfiguration = new(
        "INCOMPATIBLE_FORWARDING_CONFIGURATION");

    public TResult Match<TResult>(Func<TResult> onIncompatibleComputeLocation,
        Func<TResult> onIncompatibleForwardingConfiguration,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == IncompatibleComputeLocation => onIncompatibleComputeLocation(),
            _ when this == IncompatibleForwardingConfiguration => onIncompatibleForwardingConfiguration(),
            _ => otherwise(Value)
        };

    public void Match(Action onIncompatibleComputeLocation,
        Action onIncompatibleForwardingConfiguration,
        Action<string> otherwise)
    {
        if (this == IncompatibleComputeLocation) onIncompatibleComputeLocation();
        else if (this == IncompatibleForwardingConfiguration) onIncompatibleForwardingConfiguration();
        else otherwise(Value);
    }
}
