using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Enum;

namespace AmazonIotSitewise.Models.Enums;

/// <summary>
/// The operating system of the core device in IoT Greengrass V2. Specifying the operating system is required for MQTT-enabled, V3 gateways (gatewayVersion 3) and not applicable for Classic stream, V2 gateways (gatewayVersion 2).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CoreDeviceOperatingSystem>))]
public sealed class CoreDeviceOperatingSystem : OpenStringEnum<CoreDeviceOperatingSystem>
{
    private CoreDeviceOperatingSystem(string value) : base(value)
    {
    }

    public static readonly CoreDeviceOperatingSystem LinuxAarch64 = new("LINUX_AARCH64");

    public static readonly CoreDeviceOperatingSystem LinuxAmd64 = new("LINUX_AMD64");

    public static readonly CoreDeviceOperatingSystem WindowsAmd64 = new("WINDOWS_AMD64");

    public TResult Match<TResult>(Func<TResult> onLinuxAarch64,
        Func<TResult> onLinuxAmd64,
        Func<TResult> onWindowsAmd64,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == LinuxAarch64 => onLinuxAarch64(),
            _ when this == LinuxAmd64 => onLinuxAmd64(),
            _ when this == WindowsAmd64 => onWindowsAmd64(),
            _ => otherwise(Value)
        };

    public void Match(Action onLinuxAarch64, Action onLinuxAmd64, Action onWindowsAmd64, Action<string> otherwise)
    {
        if (this == LinuxAarch64) onLinuxAarch64();
        else if (this == LinuxAmd64) onLinuxAmd64();
        else if (this == WindowsAmd64) onWindowsAmd64();
        else otherwise(Value);
    }
}
