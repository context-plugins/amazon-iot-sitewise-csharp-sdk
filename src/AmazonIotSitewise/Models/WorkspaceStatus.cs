using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Models;
using AmazonIotSitewise.Models.Enums;

namespace AmazonIotSitewise.Models;

public record WorkspaceStatus
{
    /// <summary>
    /// The current state of the workspace.
    /// </summary>
    [JsonPropertyName("state")]
    public required StateAwsIoTSiteWiseWorkspacesApi State
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("error")]
    public WorkspaceErrorDetails? Error { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
