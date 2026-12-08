using AmazonIotSitewise.Models;

namespace AmazonIotSitewise.Requests.LoggingApi;

/// <summary>
/// The inputs of the PutLoggingOptions operation.
/// </summary>
public sealed record PutLoggingOptionsRequest
{
    public LoggingRequest? Body { get; init; }
}
