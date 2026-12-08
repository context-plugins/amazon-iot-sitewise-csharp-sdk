using AmazonIotSitewise.Models;

namespace AmazonIotSitewise.Requests.Operations;

/// <summary>
/// The inputs of the GetCaptureData operation.
/// </summary>
public sealed record GetCaptureDataRequest
{
    /// <summary>
    /// The name of the workspace that contains the capture source.
    /// </summary>
    public required string WorkspaceName { get; init; }

    public WorkspacesGetCaptureDataRequest? Body { get; init; }
}
