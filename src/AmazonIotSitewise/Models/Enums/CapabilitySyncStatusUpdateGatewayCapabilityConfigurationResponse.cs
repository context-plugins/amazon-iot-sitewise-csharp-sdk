using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Enum;

namespace AmazonIotSitewise.Models.Enums;

/// <summary>
/// The synchronization status of the gateway capability configuration. The sync status can be one of the following: IN_SYNC - The gateway is running with the latest configuration. OUT_OF_SYNC - The gateway hasn't received the latest configuration. SYNC_FAILED - The gateway rejected the latest configuration. UNKNOWN - The gateway hasn't reported its sync status. NOT_APPLICABLE - The gateway doesn't support this capability. This is most common when integrating partner data sources, because the data integration is handled externally by the partner. After you update a capability configuration, its sy
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CapabilitySyncStatusUpdateGatewayCapabilityConfigurationResponse>))]
public sealed class CapabilitySyncStatusUpdateGatewayCapabilityConfigurationResponse : OpenStringEnum<CapabilitySyncStatusUpdateGatewayCapabilityConfigurationResponse>
{
    private CapabilitySyncStatusUpdateGatewayCapabilityConfigurationResponse(string value) : base(value)
    {
    }

    public static readonly CapabilitySyncStatusUpdateGatewayCapabilityConfigurationResponse InSync = new("IN_SYNC");

    public static readonly CapabilitySyncStatusUpdateGatewayCapabilityConfigurationResponse OutOfSync = new(
        "OUT_OF_SYNC");

    public static readonly CapabilitySyncStatusUpdateGatewayCapabilityConfigurationResponse SyncFailed = new(
        "SYNC_FAILED");

    public static readonly CapabilitySyncStatusUpdateGatewayCapabilityConfigurationResponse Unknown = new("UNKNOWN");

    public static readonly CapabilitySyncStatusUpdateGatewayCapabilityConfigurationResponse NotApplicable = new(
        "NOT_APPLICABLE");

    public TResult Match<TResult>(Func<TResult> onInSync,
        Func<TResult> onOutOfSync,
        Func<TResult> onSyncFailed,
        Func<TResult> onUnknown,
        Func<TResult> onNotApplicable,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InSync => onInSync(),
            _ when this == OutOfSync => onOutOfSync(),
            _ when this == SyncFailed => onSyncFailed(),
            _ when this == Unknown => onUnknown(),
            _ when this == NotApplicable => onNotApplicable(),
            _ => otherwise(Value)
        };

    public void Match(Action onInSync,
        Action onOutOfSync,
        Action onSyncFailed,
        Action onUnknown,
        Action onNotApplicable,
        Action<string> otherwise)
    {
        if (this == InSync) onInSync();
        else if (this == OutOfSync) onOutOfSync();
        else if (this == SyncFailed) onSyncFailed();
        else if (this == Unknown) onUnknown();
        else if (this == NotApplicable) onNotApplicable();
        else otherwise(Value);
    }
}
