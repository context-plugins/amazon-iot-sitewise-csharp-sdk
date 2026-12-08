using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Models;

namespace AmazonIotSitewise.Models;

public record RetentionPeriod
{
    /// <summary>
    /// The number of days that your data is kept. If you specified a value for this parameter, the unlimited parameter must be false.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("numberOfDays")]
    public int? NumberOfDays { get; init; }

    /// <summary>
    /// If true, your data is kept indefinitely. If configured to true, you must not specify a value for the numberOfDays parameter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("unlimited")]
    public bool? Unlimited { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
