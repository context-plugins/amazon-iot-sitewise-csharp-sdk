using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Models;
using AmazonIotSitewise.Models.Enums;

namespace AmazonIotSitewise.Models;

public record ComputeNodeExecutionStatus
{
    /// <summary>
    /// Current state of the compute node execution.
    /// </summary>
    [JsonPropertyName("state")]
    public required StateAwsIoTSiteWiseExecutionsApi State
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stateDetails")]
    public ComputeNodeExecutionStateDetails? StateDetails { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
