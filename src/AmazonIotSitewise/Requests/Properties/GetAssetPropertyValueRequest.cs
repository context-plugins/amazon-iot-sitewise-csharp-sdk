namespace AmazonIotSitewise.Requests.Properties;

/// <summary>
/// The inputs of the GetAssetPropertyValue operation.
/// </summary>
public sealed record GetAssetPropertyValueRequest
{
    /// <summary>
    /// The ID of the asset, in UUID format.
    /// </summary>
    public string? AssetId { get; init; }

    /// <summary>
    /// The ID of the asset property, in UUID format.
    /// </summary>
    public string? PropertyId { get; init; }

    /// <summary>
    /// The alias that identifies the property, such as an OPC-UA server data stream path (for example, /company/windfarm/3/turbine/7/temperature). For more information, see Mapping industrial data streams to asset properties in the IoT SiteWise User Guide.
    /// </summary>
    public string? PropertyAlias { get; init; }
}
