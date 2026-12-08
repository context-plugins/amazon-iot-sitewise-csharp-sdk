using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Extensions;
using AmazonIotSitewise.Core.Models;
using AmazonIotSitewise.Models.Enums;

namespace AmazonIotSitewise.Models;

public record ContainerTaskConfiguration
{
    /// <summary>
    /// The Amazon ECR image URI for the task container.
    /// </summary>
    [JsonPropertyName("ecrUri")]
    public required string EcrUri
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the IAM role that grants the containerized workload permissions to access AWS resources.
    /// </summary>
    [JsonPropertyName("taskExecutionRole")]
    public required string TaskExecutionRole
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The processing type for compute resources.
    /// </summary>
    [JsonPropertyName("processingType")]
    public required ProcessingType ProcessingType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The processing unit allocation that determines the vCPU, memory, and GPU resources.
    /// </summary>
    [JsonPropertyName("processingUnit")]
    public required ProcessingUnit ProcessingUnit
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ephemeralStorageConfiguration")]
    public EphemeralStorageConfiguration? EphemeralStorageConfiguration { get; init; }

    /// <summary>
    /// The command to execute in the container.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("command")]
    public IReadOnlyList<string>? Command { get; init; }

    /// <summary>
    /// The timeout in seconds for task execution. Default: 3600 (1 hour).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timeoutSeconds")]
    public int? TimeoutSeconds { get; init; }

    /// <summary>
    /// Environment variables passed to the container at runtime.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("environmentVariables")]
    public IReadOnlyDictionary<string, string>? EnvironmentVariables
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Mounts attached to the container filesystem. Each mount exposes an external data source as a local directory inside the container. The service assigns each mount a container path based on the mount name. The container reads files through that path as if the data were on the local filesystem.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mounts")]
    public IReadOnlyList<Mount>? Mounts { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ContainerTaskConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EcrUri.ValueEquals(other.EcrUri)
            && TaskExecutionRole.ValueEquals(other.TaskExecutionRole)
            && ProcessingType.ValueEquals(other.ProcessingType)
            && ProcessingUnit.ValueEquals(other.ProcessingUnit)
            && EphemeralStorageConfiguration.ValueEquals(other.EphemeralStorageConfiguration)
            && Command.ValueEquals(other.Command)
            && TimeoutSeconds.ValueEquals(other.TimeoutSeconds)
            && EnvironmentVariables.ValueEquals(other.EnvironmentVariables)
            && Mounts.ValueEquals(other.Mounts)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EcrUri);
        hash.AddValue(TaskExecutionRole);
        hash.AddValue(ProcessingType);
        hash.AddValue(ProcessingUnit);
        hash.AddValue(EphemeralStorageConfiguration);
        hash.AddValue(Command);
        hash.AddValue(TimeoutSeconds);
        hash.AddValue(EnvironmentVariables);
        hash.AddValue(Mounts);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
