using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Extensions;
using AmazonIotSitewise.Core.Models;

namespace AmazonIotSitewise.Models;

public record DatasetsDataSegmentsDisassociateRequest
{
    /// <summary>
    /// The name of the workspace that contains the dataset.
    /// </summary>
    [JsonPropertyName("workspaceName")]
    public required string WorkspaceName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The list of data segment entries to disassociate from the dataset.
    /// </summary>
    [JsonPropertyName("disassociateDataSegmentEntries")]
    public required IReadOnlyList<DisassociateDataSegmentEntry> DisassociateDataSegmentEntries
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A unique, case-sensitive identifier that you provide to ensure that the request is idempotent. If you retry a request that completed successfully using the same client token, the retry succeeds without performing any further actions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientToken")]
    public string? ClientToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DatasetsDataSegmentsDisassociateRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return WorkspaceName.ValueEquals(other.WorkspaceName)
            && DisassociateDataSegmentEntries.ValueEquals(other.DisassociateDataSegmentEntries)
            && ClientToken.ValueEquals(other.ClientToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(WorkspaceName);
        hash.AddValue(DisassociateDataSegmentEntries);
        hash.AddValue(ClientToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
