using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Extensions;
using AmazonIotSitewise.Core.Models;

namespace AmazonIotSitewise.Models;

public record DatasetsRequestUpdateDataset
{
    /// <summary>
    /// The name of the workspace that contains the dataset.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("workspaceName")]
    public string? WorkspaceName { get; init; }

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
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("datasetDescription")]
    public string? DatasetDescription { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("datasetConfig")]
    public DatasetConfig? DatasetConfig { get; init; }

    /// <summary>
    /// The updated metadata for the dataset.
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

    /// <summary>
    /// A unique case-sensitive identifier that you can provide to ensure the idempotency of the request. Don't reuse this client token if a new idempotent request is required.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientToken")]
    public string? ClientToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DatasetsRequestUpdateDataset? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return WorkspaceName.ValueEquals(other.WorkspaceName)
            && DatasetName.ValueEquals(other.DatasetName)
            && DatasetDescription.ValueEquals(other.DatasetDescription)
            && DatasetConfig.ValueEquals(other.DatasetConfig)
            && Metadata.ValueEquals(other.Metadata)
            && DatasetSource.ValueEquals(other.DatasetSource)
            && ClientToken.ValueEquals(other.ClientToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(WorkspaceName);
        hash.AddValue(DatasetName);
        hash.AddValue(DatasetDescription);
        hash.AddValue(DatasetConfig);
        hash.AddValue(Metadata);
        hash.AddValue(DatasetSource);
        hash.AddValue(ClientToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
