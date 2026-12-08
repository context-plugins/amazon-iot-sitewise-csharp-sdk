using System.Net.Http;

namespace AmazonIotSitewise.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
