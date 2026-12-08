using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Extensions;
using AmazonIotSitewise.Core.Models;

namespace AmazonIotSitewise.Models;

public record DescribeExecutionResponse
{
    /// <summary>
    /// The ID of the execution.
    /// </summary>
    [JsonPropertyName("executionId")]
    public required string ExecutionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of action exectued.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("actionType")]
    public string? ActionType { get; init; }

    [JsonPropertyName("targetResource")]
    public required TargetResource TargetResource
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The version of the target resource.
    /// </summary>
    [JsonPropertyName("targetResourceVersion")]
    public required string TargetResourceVersion
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resolveTo")]
    public ResolveTo? ResolveTo { get; init; }

    /// <summary>
    /// The time the process started.
    /// </summary>
    [JsonPropertyName("executionStartTime")]
    public required DateTimeOffset ExecutionStartTime { get; init; }

    /// <summary>
    /// The time the process ended.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("executionEndTime")]
    public DateTimeOffset? ExecutionEndTime { get; init; }

    [JsonPropertyName("executionStatus")]
    public required ExecutionStatus ExecutionStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The result of the execution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("executionResult")]
    public IReadOnlyDictionary<string, string>? ExecutionResult
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Provides detailed information about the execution of your anomaly detection models. This includes model metrics and training timestamps for both training and inference actions. The training action (Amazon Web Services/ANOMALY_DETECTION_TRAINING), includes performance metrics that help you compare different versions of your anomaly detection models. These metrics provide insights into the model's performance during the training process. The inference action (Amazon Web Services/ANOMALY_DETECTION_INFERENCE), includes information about the results of executing your anomaly detection models. This
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("executionDetails")]
    public IReadOnlyDictionary<string, string>? ExecutionDetails
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Entity version used for the execution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("executionEntityVersion")]
    public string? ExecutionEntityVersion { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeExecutionResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ExecutionId.ValueEquals(other.ExecutionId)
            && ActionType.ValueEquals(other.ActionType)
            && TargetResource.ValueEquals(other.TargetResource)
            && TargetResourceVersion.ValueEquals(other.TargetResourceVersion)
            && ResolveTo.ValueEquals(other.ResolveTo)
            && ExecutionStartTime.ValueEquals(other.ExecutionStartTime)
            && ExecutionEndTime.ValueEquals(other.ExecutionEndTime)
            && ExecutionStatus.ValueEquals(other.ExecutionStatus)
            && ExecutionResult.ValueEquals(other.ExecutionResult)
            && ExecutionDetails.ValueEquals(other.ExecutionDetails)
            && ExecutionEntityVersion.ValueEquals(other.ExecutionEntityVersion)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ExecutionId);
        hash.AddValue(ActionType);
        hash.AddValue(TargetResource);
        hash.AddValue(TargetResourceVersion);
        hash.AddValue(ResolveTo);
        hash.AddValue(ExecutionStartTime);
        hash.AddValue(ExecutionEndTime);
        hash.AddValue(ExecutionStatus);
        hash.AddValue(ExecutionResult);
        hash.AddValue(ExecutionDetails);
        hash.AddValue(ExecutionEntityVersion);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
