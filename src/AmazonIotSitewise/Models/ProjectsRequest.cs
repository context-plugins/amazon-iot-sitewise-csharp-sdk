using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Extensions;
using AmazonIotSitewise.Core.Models;

namespace AmazonIotSitewise.Models;

public record ProjectsRequest
{
    /// <summary>
    /// The ID of the portal in which to create the project.
    /// </summary>
    [JsonPropertyName("portalId")]
    public required string PortalId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A friendly name for the project.
    /// </summary>
    [JsonPropertyName("projectName")]
    public required string ProjectName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A description for the project.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("projectDescription")]
    public string? ProjectDescription { get; init; }

    /// <summary>
    /// A unique case-sensitive identifier that you can provide to ensure the idempotency of the request. Don't reuse this client token if a new idempotent request is required.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientToken")]
    public string? ClientToken { get; init; }

    /// <summary>
    /// A list of key-value pairs that contain metadata for the project. For more information, see Tagging your IoT SiteWise resources in the IoT SiteWise User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ProjectsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PortalId.ValueEquals(other.PortalId)
            && ProjectName.ValueEquals(other.ProjectName)
            && ProjectDescription.ValueEquals(other.ProjectDescription)
            && ClientToken.ValueEquals(other.ClientToken)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PortalId);
        hash.AddValue(ProjectName);
        hash.AddValue(ProjectDescription);
        hash.AddValue(ClientToken);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
