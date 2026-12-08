using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Models;

namespace AmazonIotSitewise.Models;

public record ComputationModelResolveToResourceSummary
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resolveTo")]
    public ResolveTo? ResolveTo { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
