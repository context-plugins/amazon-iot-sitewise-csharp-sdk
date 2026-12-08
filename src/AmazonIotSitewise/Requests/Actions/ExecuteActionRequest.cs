using AmazonIotSitewise.Models;

namespace AmazonIotSitewise.Requests.Actions;

/// <summary>
/// The inputs of the ExecuteAction operation.
/// </summary>
public sealed record ExecuteActionRequest
{
    public ActionsRequest? Body { get; init; }
}
