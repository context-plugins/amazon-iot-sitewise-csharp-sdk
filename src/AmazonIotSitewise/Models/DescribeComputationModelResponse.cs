using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Extensions;
using AmazonIotSitewise.Core.Models;

namespace AmazonIotSitewise.Models;

public record DescribeComputationModelResponse
{
    /// <summary>
    /// The ID of the computation model.
    /// </summary>
    [JsonPropertyName("computationModelId")]
    public required string ComputationModelId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the computation model, which has the following format. arn:${Partition}:iotsitewise:${Region}:${Account}:computation-model/${ComputationModelId}
    /// </summary>
    [JsonPropertyName("computationModelArn")]
    public required string ComputationModelArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the computation model.
    /// </summary>
    [JsonPropertyName("computationModelName")]
    public required string ComputationModelName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description of the computation model.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("computationModelDescription")]
    public string? ComputationModelDescription { get; init; }

    [JsonPropertyName("computationModelConfiguration")]
    public required ComputationModelConfiguration ComputationModelConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The data binding for the computation model. Key is a variable name defined in configuration. Value is a ComputationModelDataBindingValue referenced by the variable.
    /// </summary>
    [JsonPropertyName("computationModelDataBinding")]
    public required IReadOnlyDictionary<string, ComputationModelDataBindingValue> ComputationModelDataBinding
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    /// <summary>
    /// The model creation date, in Unix epoch time.
    /// </summary>
    [JsonPropertyName("computationModelCreationDate")]
    public required DateTimeOffset ComputationModelCreationDate { get; init; }

    /// <summary>
    /// The date the model was last updated, in Unix epoch time.
    /// </summary>
    [JsonPropertyName("computationModelLastUpdateDate")]
    public required DateTimeOffset ComputationModelLastUpdateDate { get; init; }

    [JsonPropertyName("computationModelStatus")]
    public required ComputationModelStatus ComputationModelStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The version of the computation model.
    /// </summary>
    [JsonPropertyName("computationModelVersion")]
    public required string ComputationModelVersion
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The available actions for this computation model.
    /// </summary>
    [JsonPropertyName("actionDefinitions")]
    public required IReadOnlyList<ActionDefinition> ActionDefinitions
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeComputationModelResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ComputationModelId.ValueEquals(other.ComputationModelId)
            && ComputationModelArn.ValueEquals(other.ComputationModelArn)
            && ComputationModelName.ValueEquals(other.ComputationModelName)
            && ComputationModelDescription.ValueEquals(other.ComputationModelDescription)
            && ComputationModelConfiguration.ValueEquals(other.ComputationModelConfiguration)
            && ComputationModelDataBinding.ValueEquals(other.ComputationModelDataBinding)
            && ComputationModelCreationDate.ValueEquals(other.ComputationModelCreationDate)
            && ComputationModelLastUpdateDate.ValueEquals(other.ComputationModelLastUpdateDate)
            && ComputationModelStatus.ValueEquals(other.ComputationModelStatus)
            && ComputationModelVersion.ValueEquals(other.ComputationModelVersion)
            && ActionDefinitions.ValueEquals(other.ActionDefinitions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ComputationModelId);
        hash.AddValue(ComputationModelArn);
        hash.AddValue(ComputationModelName);
        hash.AddValue(ComputationModelDescription);
        hash.AddValue(ComputationModelConfiguration);
        hash.AddValue(ComputationModelDataBinding);
        hash.AddValue(ComputationModelCreationDate);
        hash.AddValue(ComputationModelLastUpdateDate);
        hash.AddValue(ComputationModelStatus);
        hash.AddValue(ComputationModelVersion);
        hash.AddValue(ActionDefinitions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
