using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Models;
using AmazonIotSitewise.Models.Enums;

namespace AmazonIotSitewise.Models;

public record DescribeEnrichmentJobResponse
{
    /// <summary>
    /// The unique identifier of the enrichment job.
    /// </summary>
    [JsonPropertyName("jobId")]
    public required string JobId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Current status of the enrichment job. Possible values: PENDING: Job is waiting to start processing RUNNING: Job is actively processing video data COMPLETED: Job finished successfully; embeddings available in IoT SiteWise FAILED: Job encountered an error; see failureMessage for details TIMED_OUT: Job exceeded maximum processing time limit CANCELLED: Job was cancelled by user request
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusDescribeEnrichmentJobResponse Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the IoT SiteWise workspace containing the job.
    /// </summary>
    [JsonPropertyName("workspaceName")]
    public required string WorkspaceName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of enrichment job, derived from the job configuration. Currently EVENT_DETECTION is the only supported type.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("jobType")]
    public string JobType { get; private init; } = "EVENT_DETECTION";

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("jobConfiguration")]
    public required EnrichmentJobConfiguration JobConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Timestamp when the enrichment job was created in ISO 8601 format.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required string CreatedAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Timestamp when the job status was last updated in ISO 8601 format. Useful for tracking recent activity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updatedAt")]
    public string? UpdatedAt { get; init; }

    /// <summary>
    /// Timestamp when the job completed successfully in ISO 8601 format. Only present if status is COMPLETED.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("completedAt")]
    public string? CompletedAt { get; init; }

    /// <summary>
    /// Timestamp when the job was cancelled in ISO 8601 format. Only present if status is CANCELLED.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cancelledAt")]
    public string? CancelledAt { get; init; }

    /// <summary>
    /// Human-readable error message explaining why the job failed. Only present if status is FAILED. Use this information to diagnose configuration issues, permission problems, or data processing errors.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failureMessage")]
    public string? FailureMessage { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
