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
using AmazonIotSitewise.Requests.Actions;

namespace AmazonIotSitewise.Api;

public sealed class Actions
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Actions(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Describe Action
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeActionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeActionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves information about an action.
    /// </remarks>
    public Task<DescribeActionResponse> DescribeAction(DescribeActionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/actions/{actionId}"),
            [new TemplateParam("actionId", request.ActionId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeActionResponse>(),
            DescribeActionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Action
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeActionResponse"/> of <see cref="DescribeActionError"/> instance.</returns>
    /// <remarks>
    /// Retrieves information about an action.
    /// </remarks>
    public Task<ApiResult<DescribeActionResponse, DescribeActionError>> DescribeActionAsResult(DescribeActionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/actions/{actionId}"),
            [new TemplateParam("actionId", request.ActionId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeActionResponse>(),
            DescribeActionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Execute Action
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ExecuteActionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ExecuteActionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Executes an action on a target resource.
    /// </remarks>
    public Task<ExecuteActionResponse> ExecuteAction(ExecuteActionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/actions"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ExecuteActionResponse>(),
            ExecuteActionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Execute Action
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ExecuteActionResponse"/> of <see cref="ExecuteActionError"/> instance.</returns>
    /// <remarks>
    /// Executes an action on a target resource.
    /// </remarks>
    public Task<ApiResult<ExecuteActionResponse, ExecuteActionError>> ExecuteActionAsResult(ExecuteActionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/actions"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ExecuteActionResponse>(),
            ExecuteActionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Actions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListActionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListActionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a paginated list of actions for a specific target resource.
    /// </remarks>
    public Task<ListActionsResponse> ListActions(ListActionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/actions"),
            [],
            [
                new Param("targetResourceType", request.TargetResourceType),
                new Param("targetResourceId", request.TargetResourceId),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
                new Param("resolveToResourceType", request.ResolveToResourceType),
                new Param("resolveToResourceId", request.ResolveToResourceId),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListActionsResponse>(),
            ListActionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Actions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListActionsResponse"/> of <see cref="ListActionsError"/> instance.</returns>
    /// <remarks>
    /// Retrieves a paginated list of actions for a specific target resource.
    /// </remarks>
    public Task<ApiResult<ListActionsResponse, ListActionsError>> ListActionsAsResult(ListActionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/actions"),
            [],
            [
                new Param("targetResourceType", request.TargetResourceType),
                new Param("targetResourceId", request.TargetResourceId),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
                new Param("resolveToResourceType", request.ResolveToResourceType),
                new Param("resolveToResourceId", request.ResolveToResourceId),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListActionsResponse>(),
            ListActionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
