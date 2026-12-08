using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Models;

namespace AmazonIotSitewise.Models;

public record DescribeProjectResponse
{
    /// <summary>
    /// The ID of the project.
    /// </summary>
    [JsonPropertyName("projectId")]
    public required string ProjectId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the project, which has the following format. arn:${Partition}:iotsitewise:${Region}:${Account}:project/${ProjectId}
    /// </summary>
    [JsonPropertyName("projectArn")]
    public required string ProjectArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the project.
    /// </summary>
    [JsonPropertyName("projectName")]
    public required string ProjectName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the portal that the project is in.
    /// </summary>
    [JsonPropertyName("portalId")]
    public required string PortalId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The project's description.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("projectDescription")]
    public string? ProjectDescription { get; init; }

    /// <summary>
    /// The date the project was created, in Unix epoch time.
    /// </summary>
    [JsonPropertyName("projectCreationDate")]
    public required DateTimeOffset ProjectCreationDate { get; init; }

    /// <summary>
    /// The date the project was last updated, in Unix epoch time.
    /// </summary>
    [JsonPropertyName("projectLastUpdateDate")]
    public required DateTimeOffset ProjectLastUpdateDate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
