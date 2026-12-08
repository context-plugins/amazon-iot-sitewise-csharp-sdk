using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Models;
using AmazonIotSitewise.Models.Enums;

namespace AmazonIotSitewise.Models;

public record PipelineExecutionStatus
{
    /// <summary>
    /// Current state of the pipeline execution.
    /// </summary>
    [JsonPropertyName("state")]
    public required StatePipelineExecutionStatus State
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stateDetails")]
    public PipelineExecutionStateDetails? StateDetails { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
