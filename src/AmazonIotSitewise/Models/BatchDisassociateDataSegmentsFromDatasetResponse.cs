using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Extensions;
using AmazonIotSitewise.Core.Models;

namespace AmazonIotSitewise.Models;

public record BatchDisassociateDataSegmentsFromDatasetResponse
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
    /// The version of the dataset after disassociation.
    /// </summary>
    [JsonPropertyName("datasetVersion")]
    public required string DatasetVersion
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of data segment disassociations that failed.
    /// </summary>
    [JsonPropertyName("failedDisassociations")]
    public required IReadOnlyList<FailedDataSegmentDisassociation> FailedDisassociations
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BatchDisassociateDataSegmentsFromDatasetResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DatasetId.ValueEquals(other.DatasetId)
            && DatasetVersion.ValueEquals(other.DatasetVersion)
            && FailedDisassociations.ValueEquals(other.FailedDisassociations)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DatasetId);
        hash.AddValue(DatasetVersion);
        hash.AddValue(FailedDisassociations);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
