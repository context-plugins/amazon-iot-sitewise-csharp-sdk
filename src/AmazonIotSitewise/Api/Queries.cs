using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AmazonIotSitewise.Core;
using AmazonIotSitewise.Core.Exceptions;
using AmazonIotSitewise.Core.Models;
using AmazonIotSitewise.Core.Request;
using AmazonIotSitewise.Core.Response;
using AmazonIotSitewise.Errors;
using AmazonIotSitewise.Models;
using AmazonIotSitewise.Requests.Queries;

namespace AmazonIotSitewise.Api;

public sealed class Queries
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Queries(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Describe Query
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeQueryResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeQueryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves information about a query, including its status.
    /// </remarks>
    public Task<DescribeQueryResponse> DescribeQuery(DescribeQueryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/workspaces/{workspaceName}/queries/{queryId}"),
            [new TemplateParam("workspaceName", request.WorkspaceName), new TemplateParam("queryId", request.QueryId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeQueryResponse>(),
            DescribeQueryError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Query
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeQueryResponse"/> of <see cref="DescribeQueryError"/> instance.</returns>
    /// <remarks>
    /// Retrieves information about a query, including its status.
    /// </remarks>
    public Task<ApiResult<DescribeQueryResponse, DescribeQueryError>> DescribeQueryAsResult(DescribeQueryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/workspaces/{workspaceName}/queries/{queryId}"),
            [new TemplateParam("workspaceName", request.WorkspaceName), new TemplateParam("queryId", request.QueryId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeQueryResponse>(),
            DescribeQueryError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Execute Query
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ExecuteQueryResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ExecuteQueryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Run SQL queries to retrieve metadata and time-series data from asset models, assets, measurements, metrics, transforms, and aggregates.
    /// </remarks>
    public Task<ExecuteQueryResponse> ExecuteQuery(ExecuteQueryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/queries/execution"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ExecuteQueryResponse>(),
            ExecuteQueryError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Execute Query
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ExecuteQueryResponse"/> of <see cref="ExecuteQueryError"/> instance.</returns>
    /// <remarks>
    /// Run SQL queries to retrieve metadata and time-series data from asset models, assets, measurements, metrics, transforms, and aggregates.
    /// </remarks>
    public Task<ApiResult<ExecuteQueryResponse, ExecuteQueryError>> ExecuteQueryAsResult(ExecuteQueryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/queries/execution"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ExecuteQueryResponse>(),
            ExecuteQueryError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Queries
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListQueriesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListQueriesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a paginated list of queries for a workspace.
    /// </remarks>
    public Task<ListQueriesResponse> ListQueries(ListQueriesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/workspaces/{workspaceName}/queries"),
            [new TemplateParam("workspaceName", request.WorkspaceName)],
            [
                new Param("filter", request.Filter),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListQueriesResponse>(),
            ListQueriesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Queries
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListQueriesResponse"/> of <see cref="ListQueriesError"/> instance.</returns>
    /// <remarks>
    /// Retrieves a paginated list of queries for a workspace.
    /// </remarks>
    public Task<ApiResult<ListQueriesResponse, ListQueriesError>> ListQueriesAsResult(ListQueriesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/workspaces/{workspaceName}/queries"),
            [new TemplateParam("workspaceName", request.WorkspaceName)],
            [
                new Param("filter", request.Filter),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListQueriesResponse>(),
            ListQueriesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Query
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StartQueryResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StartQueryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Starts an asynchronous SQL query against workspace telemetry, annotations, data segment, and dataset data.
    /// </remarks>
    public Task<StartQueryResponse> StartQuery(StartQueryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/workspaces/{workspaceName}/queries"),
            [new TemplateParam("workspaceName", request.WorkspaceName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartQueryResponse>(),
            StartQueryError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Query
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="StartQueryResponse"/> of <see cref="StartQueryError"/> instance.</returns>
    /// <remarks>
    /// Starts an asynchronous SQL query against workspace telemetry, annotations, data segment, and dataset data.
    /// </remarks>
    public Task<ApiResult<StartQueryResponse, StartQueryError>> StartQueryAsResult(StartQueryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/workspaces/{workspaceName}/queries"),
            [new TemplateParam("workspaceName", request.WorkspaceName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartQueryResponse>(),
            StartQueryError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
