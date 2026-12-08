using AmazonIotSitewise.Core;
using AmazonIotSitewise.Core.Authentication;
using AmazonIotSitewise.Core.Authentication.ApiKey;

namespace AmazonIotSitewise;

internal sealed class AuthSchemes
{
    public IAuthScheme Sigv4 { get; }

    public AuthSchemes(AmazonIotSitewiseClientOptions options)
    {
        Sigv4 =
            ApiKeyHeaderScheme.Create(
                "Sigv4",
                "Authorization",
                options.Sigv4Provider,
                options.Sigv4 ?? EnvironmentVariables.Get("AMAZON_IOT_SITEWISE_SIGV4"));
    }
}
