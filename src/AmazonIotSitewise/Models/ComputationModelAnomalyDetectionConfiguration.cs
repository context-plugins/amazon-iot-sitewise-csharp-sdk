using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Models;

namespace AmazonIotSitewise.Models;

public record ComputationModelAnomalyDetectionConfiguration
{
    /// <summary>
    /// Define the variable name associated with input properties, with the following format ${VariableName}.
    /// </summary>
    [JsonPropertyName("inputProperties")]
    public required string InputProperties
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Define the variable name associated with the result property, and the following format ${VariableName}.
    /// </summary>
    [JsonPropertyName("resultProperty")]
    public required string ResultProperty
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
