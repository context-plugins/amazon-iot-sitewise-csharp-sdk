using AmazonIotSitewise.Models;

namespace AmazonIotSitewise.Requests.Operations;

/// <summary>
/// The inputs of the InvokeAssistant operation.
/// </summary>
public sealed record InvokeAssistantRequest
{
    public AssistantInvocationRequest? Body { get; init; }
}
