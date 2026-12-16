using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Models;

namespace AmazonIotSitewise.Models;

public record AssetRelationshipSummary
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hierarchyInfo")]
    public AssetHierarchyInfo? HierarchyInfo { get; init; }

    /// <summary>
    /// The relationship type of the assets in this relationship. This value is one of the following: HIERARCHY – The assets are related through an asset hierarchy. If you specify this relationship type, this asset relationship includes the hierarchyInfo object.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("relationshipType")]
    public string RelationshipType { get; private init; } = "HIERARCHY";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
