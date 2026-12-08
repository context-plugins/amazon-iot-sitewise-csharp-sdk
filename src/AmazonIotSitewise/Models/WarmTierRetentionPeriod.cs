using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Models;

namespace AmazonIotSitewise.Models;

public record WarmTierRetentionPeriod
{
    /// <summary>
    /// The number of days the data is stored in the warm tier.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("numberOfDays")]
    public int? NumberOfDays { get; init; }

    /// <summary>
    /// If set to true, the data is stored indefinitely in the warm tier.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("unlimited")]
    public bool? Unlimited { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
