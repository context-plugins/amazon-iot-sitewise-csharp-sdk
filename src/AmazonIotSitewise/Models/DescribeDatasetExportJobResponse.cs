using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Models;
using AmazonIotSitewise.Models.Enums;

namespace AmazonIotSitewise.Models;

public record DescribeDatasetExportJobResponse
{
    /// <summary>
    /// The unique identifier for the dataset export job.
    /// </summary>
    [JsonPropertyName("jobId")]
    public required string JobId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the workspace that contains the dataset export job.
    /// </summary>
    [JsonPropertyName("workspaceName")]
    public required string WorkspaceName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the dataset export job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jobName")]
    public string? JobName { get; init; }

    /// <summary>
    /// The current status of the dataset export job.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusAwsIoTSiteWiseDatasetExportJobsApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp when the job started processing.
    /// </summary>
    [JsonPropertyName("startedAt")]
    public required string StartedAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp when the job completed, or null if the job is still running.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("completedAt")]
    public string? CompletedAt { get; init; }

    /// <summary>
    /// The S3 URI where output clips are written.
    /// </summary>
    [JsonPropertyName("destinationS3Uri")]
    public required string DestinationS3Uri
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("errorReportLocation")]
    public required ExportErrorReportLocation ErrorReportLocation
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("input")]
    public required ProcessingInput Input
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
