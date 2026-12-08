using System.Net.Http;
using AmazonIotSitewise.Api;
using AmazonIotSitewise.Core;
using AmazonIotSitewise.Core.Configuration;
using AmazonIotSitewise.Core.Logging;
using AmazonIotSitewise.Core.Models;

namespace AmazonIotSitewise;

/// <summary>
/// Generated from AWS's published Smithy model for AWS IoT SiteWise. 5 operation(s).
/// </summary>
public sealed class AmazonIotSitewiseClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AmazonIotSitewiseClient(HttpClient httpClient, AmazonIotSitewiseClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AmazonIotSitewiseClient/2019-12-02 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2019-12-02"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AMAZON_IOT_SITEWISE_LOG"),
            "AmazonIotSitewiseClient",
            options.TimeProvider);
        var responseContexts = new ResponseContextFactory(options.TimeProvider, options.StreamReadTimeout);
        _rawClient =
            new RawClient(
                httpClient,
                urlFactory,
                headersFactory,
                retryPolicy,
                sendTimeout,
                httpLogger,
                options.Hooks,
                responseContexts);
        _auth = new AuthSchemes(options);
    }

    public AccessPolicies AccessPolicies => field ??= new AccessPolicies(_rawClient, _server, _auth);

    public Actions Actions => field ??= new Actions(_rawClient, _server, _auth);

    public Applications Applications => field ??= new Applications(_rawClient, _server, _auth);

    public AssetModelInterfaceRelationship AssetModelInterfaceRelationship =>
        field ??= new AssetModelInterfaceRelationship(_rawClient, _server, _auth);

    public AssetModels AssetModels => field ??= new AssetModels(_rawClient, _server, _auth);

    public Assets Assets => field ??= new Assets(_rawClient, _server, _auth);

    public Cancel Cancel => field ??= new Cancel(_rawClient, _server, _auth);

    public CompositeModels CompositeModels => field ??= new CompositeModels(_rawClient, _server, _auth);

    public ComputationModels ComputationModels => field ??= new ComputationModels(_rawClient, _server, _auth);

    public ConfigurationApi ConfigurationApi => field ??= new ConfigurationApi(_rawClient, _server, _auth);

    public Dashboards Dashboards => field ??= new Dashboards(_rawClient, _server, _auth);

    public DataSegments DataSegments => field ??= new DataSegments(_rawClient, _server, _auth);

    public DatasetExportJobs DatasetExportJobs => field ??= new DatasetExportJobs(_rawClient, _server, _auth);

    public Datasets Datasets => field ??= new Datasets(_rawClient, _server, _auth);

    public EnrichmentJobs EnrichmentJobs => field ??= new EnrichmentJobs(_rawClient, _server, _auth);

    public Executions Executions => field ??= new Executions(_rawClient, _server, _auth);

    public Gateways Gateways => field ??= new Gateways(_rawClient, _server, _auth);

    public Jobs Jobs => field ??= new Jobs(_rawClient, _server, _auth);

    public LoggingApi LoggingApi => field ??= new LoggingApi(_rawClient, _server, _auth);

    public Operations Operations => field ??= new Operations(_rawClient, _server, _auth);

    public Pipelines Pipelines => field ??= new Pipelines(_rawClient, _server, _auth);

    public Portals Portals => field ??= new Portals(_rawClient, _server, _auth);

    public Projects Projects => field ??= new Projects(_rawClient, _server, _auth);

    public Properties Properties => field ??= new Properties(_rawClient, _server, _auth);

    public Queries Queries => field ??= new Queries(_rawClient, _server, _auth);

    public Searches Searches => field ??= new Searches(_rawClient, _server, _auth);

    public Tags Tags => field ??= new Tags(_rawClient, _server, _auth);

    public Tasks Tasks => field ??= new Tasks(_rawClient, _server, _auth);

    public TimeSeries TimeSeries => field ??= new TimeSeries(_rawClient, _server, _auth);

    public Workspaces Workspaces => field ??= new Workspaces(_rawClient, _server, _auth);
}
