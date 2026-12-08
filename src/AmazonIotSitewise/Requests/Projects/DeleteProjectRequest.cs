namespace AmazonIotSitewise.Requests.Projects;

/// <summary>
/// The inputs of the DeleteProject operation.
/// </summary>
public sealed record DeleteProjectRequest
{
    /// <summary>
    /// The ID of the project.
    /// </summary>
    public required string ProjectId { get; init; }

    /// <summary>
    /// A unique case-sensitive identifier that you can provide to ensure the idempotency of the request. Don't reuse this client token if a new idempotent request is required.
    /// </summary>
    public string? ClientToken { get; init; }
}
