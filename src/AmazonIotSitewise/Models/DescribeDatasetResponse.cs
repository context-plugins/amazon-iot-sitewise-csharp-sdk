using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Extensions;
using AmazonIotSitewise.Core.Models;
using AmazonIotSitewise.Models.Enums;

namespace AmazonIotSitewise.Models;

public record DescribeDatasetResponse
{
    /// <summary>
    /// The ID of the dataset.
    /// </summary>
    [JsonPropertyName("datasetId")]
    public required string DatasetId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the dataset. The format is arn:${Partition}:iotsitewise:${Region}:${Account}:dataset/${DatasetId}.
    /// </summary>
    [JsonPropertyName("datasetArn")]
    public required string DatasetArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the dataset.
    /// </summary>
    [JsonPropertyName("datasetName")]
    public required string DatasetName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A description about the dataset, and its functionality.
    /// </summary>
    [JsonPropertyName("datasetDescription")]
    public required string DatasetDescription
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of dataset: a session dataset, a curated dataset, or a connection to an external datasource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("datasetType")]
    public DatasetType? DatasetType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("datasetConfig")]
    public DatasetConfig? DatasetConfig { get; init; }

    /// <summary>
    /// The name of the workspace that contains the dataset.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("workspaceName")]
    public string? WorkspaceName { get; init; }

    /// <summary>
    /// The metadata for the dataset.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metadata")]
    public IReadOnlyDictionary<string, string>? Metadata
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonPropertyName("datasetSource")]
    public required DatasetSource DatasetSource
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("datasetStatus")]
    public required DatasetStatus DatasetStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The dataset creation date, in Unix epoch time.
    /// </summary>
    [JsonPropertyName("datasetCreationDate")]
    public required DateTimeOffset DatasetCreationDate { get; init; }

    /// <summary>
    /// The date the dataset was last updated, in Unix epoch time.
    /// </summary>
    [JsonPropertyName("datasetLastUpdateDate")]
    public required DateTimeOffset DatasetLastUpdateDate { get; init; }

    /// <summary>
    /// The version of the dataset.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("datasetVersion")]
    public string? DatasetVersion { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enrichmentStatus")]
    public DatasetEnrichment? EnrichmentStatus { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeDatasetResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DatasetId.ValueEquals(other.DatasetId)
            && DatasetArn.ValueEquals(other.DatasetArn)
            && DatasetName.ValueEquals(other.DatasetName)
            && DatasetDescription.ValueEquals(other.DatasetDescription)
            && DatasetType.ValueEquals(other.DatasetType)
            && DatasetConfig.ValueEquals(other.DatasetConfig)
            && WorkspaceName.ValueEquals(other.WorkspaceName)
            && Metadata.ValueEquals(other.Metadata)
            && DatasetSource.ValueEquals(other.DatasetSource)
            && DatasetStatus.ValueEquals(other.DatasetStatus)
            && DatasetCreationDate.ValueEquals(other.DatasetCreationDate)
            && DatasetLastUpdateDate.ValueEquals(other.DatasetLastUpdateDate)
            && DatasetVersion.ValueEquals(other.DatasetVersion)
            && EnrichmentStatus.ValueEquals(other.EnrichmentStatus)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DatasetId);
        hash.AddValue(DatasetArn);
        hash.AddValue(DatasetName);
        hash.AddValue(DatasetDescription);
        hash.AddValue(DatasetType);
        hash.AddValue(DatasetConfig);
        hash.AddValue(WorkspaceName);
        hash.AddValue(Metadata);
        hash.AddValue(DatasetSource);
        hash.AddValue(DatasetStatus);
        hash.AddValue(DatasetCreationDate);
        hash.AddValue(DatasetLastUpdateDate);
        hash.AddValue(DatasetVersion);
        hash.AddValue(EnrichmentStatus);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
