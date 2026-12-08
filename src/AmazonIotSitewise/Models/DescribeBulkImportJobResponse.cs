using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Extensions;
using AmazonIotSitewise.Core.Models;
using AmazonIotSitewise.Models.Enums;

namespace AmazonIotSitewise.Models;

public record DescribeBulkImportJobResponse
{
    /// <summary>
    /// The ID of the job.
    /// </summary>
    [JsonPropertyName("jobId")]
    public required string JobId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique name that helps identify the job request.
    /// </summary>
    [JsonPropertyName("jobName")]
    public required string JobName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of the bulk import job can be one of following values: PENDING – IoT SiteWise is waiting for the current bulk import job to finish. CANCELLED – The bulk import job has been canceled. RUNNING – IoT SiteWise is processing your request to import your data from Amazon S3. COMPLETED – IoT SiteWise successfully completed your request to import data from Amazon S3. FAILED – IoT SiteWise couldn't process your request to import data from Amazon S3. You can use logs saved in the specified error report location in Amazon S3 to troubleshoot issues. COMPLETED_WITH_FAILURES – IoT SiteWise complet
    /// </summary>
    [JsonPropertyName("jobStatus")]
    public required JobStatus JobStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the IAM role that allows IoT SiteWise to read Amazon S3 data.
    /// </summary>
    [JsonPropertyName("jobRoleArn")]
    public required string JobRoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The files in the specified Amazon S3 bucket that contain your data. You can specify up to 100 files for each bulk import job. Each file supports the following size limits: Parquet files – Up to 256 MiB. Other file formats – Up to 5 GiB.
    /// </summary>
    [JsonPropertyName("files")]
    public required IReadOnlyList<File> Files
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("errorReportLocation")]
    public required ErrorReportLocation ErrorReportLocation
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jobConfiguration")]
    public JobConfiguration? JobConfiguration { get; init; }

    /// <summary>
    /// The date the job was created, in Unix epoch TIME.
    /// </summary>
    [JsonPropertyName("jobCreationDate")]
    public required DateTimeOffset JobCreationDate { get; init; }

    /// <summary>
    /// The date the job was last updated, in Unix epoch time.
    /// </summary>
    [JsonPropertyName("jobLastUpdateDate")]
    public required DateTimeOffset JobLastUpdateDate { get; init; }

    /// <summary>
    /// If set to true, ingest new data into IoT SiteWise storage. Measurements with notifications, metrics and transforms are computed. If set to false, historical data is ingested into IoT SiteWise as is.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("adaptiveIngestion")]
    public bool? AdaptiveIngestion { get; init; }

    /// <summary>
    /// If set to true, your data files is deleted from S3, after ingestion into IoT SiteWise storage.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deleteFilesAfterImport")]
    public bool? DeleteFilesAfterImport { get; init; }

    /// <summary>
    /// The ID of the dataset.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("datasetId")]
    public string? DatasetId { get; init; }

    /// <summary>
    /// The name of the workspace.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("workspaceName")]
    public string? WorkspaceName { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeBulkImportJobResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return JobId.ValueEquals(other.JobId)
            && JobName.ValueEquals(other.JobName)
            && JobStatus.ValueEquals(other.JobStatus)
            && JobRoleArn.ValueEquals(other.JobRoleArn)
            && Files.ValueEquals(other.Files)
            && ErrorReportLocation.ValueEquals(other.ErrorReportLocation)
            && JobConfiguration.ValueEquals(other.JobConfiguration)
            && JobCreationDate.ValueEquals(other.JobCreationDate)
            && JobLastUpdateDate.ValueEquals(other.JobLastUpdateDate)
            && AdaptiveIngestion.ValueEquals(other.AdaptiveIngestion)
            && DeleteFilesAfterImport.ValueEquals(other.DeleteFilesAfterImport)
            && DatasetId.ValueEquals(other.DatasetId)
            && WorkspaceName.ValueEquals(other.WorkspaceName)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(JobId);
        hash.AddValue(JobName);
        hash.AddValue(JobStatus);
        hash.AddValue(JobRoleArn);
        hash.AddValue(Files);
        hash.AddValue(ErrorReportLocation);
        hash.AddValue(JobConfiguration);
        hash.AddValue(JobCreationDate);
        hash.AddValue(JobLastUpdateDate);
        hash.AddValue(AdaptiveIngestion);
        hash.AddValue(DeleteFilesAfterImport);
        hash.AddValue(DatasetId);
        hash.AddValue(WorkspaceName);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
