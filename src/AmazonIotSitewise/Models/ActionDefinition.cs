using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Models;

namespace AmazonIotSitewise.Models;

public record ActionDefinition
{
    /// <summary>
    /// The ID of the action definition.
    /// </summary>
    [JsonPropertyName("actionDefinitionId")]
    public required string ActionDefinitionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the action definition.
    /// </summary>
    [JsonPropertyName("actionName")]
    public required string ActionName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of the action definition.
    /// </summary>
    [JsonPropertyName("actionType")]
    public required string ActionType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
