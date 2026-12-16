using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AmazonIotSitewise.Core;
using AmazonIotSitewise.Core.Exceptions;
using AmazonIotSitewise.Core.Extensions;
using AmazonIotSitewise.Core.Models;
using AmazonIotSitewise.Core.Request;
using AmazonIotSitewise.Core.Response;
using AmazonIotSitewise.Errors;
using AmazonIotSitewise.Models;
using AmazonIotSitewise.Requests.Executions;

namespace AmazonIotSitewise.Api;

public sealed class Executions
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Executions(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Describe Execution
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeExecutionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeExecutionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves information about the execution.
    /// </remarks>
    public Task<DescribeExecutionResponse> DescribeExecution(DescribeExecutionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/executions/{executionId}"),
            [new TemplateParam("executionId", request.ExecutionId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeExecutionResponse>(),
            DescribeExecutionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Execution
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeExecutionResponse"/> of <see cref="DescribeExecutionError"/> instance.</returns>
    /// <remarks>
    /// Retrieves information about the execution.
    /// </remarks>
    public Task<ApiResult<DescribeExecutionResponse, DescribeExecutionError>> DescribeExecutionAsResult(DescribeExecutionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/executions/{executionId}"),
            [new TemplateParam("executionId", request.ExecutionId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeExecutionResponse>(),
            DescribeExecutionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Pipeline Execution
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribePipelineExecutionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribePipelineExecutionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves detailed information about a specific pipeline execution, including the overall execution status and the status of each individual compute node. Use this operation to monitor execution progress and inspect per-node results, environment variables, and error details.
    /// </remarks>
    public Task<DescribePipelineExecutionResponse> DescribePipelineExecution(DescribePipelineExecutionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/workspaces/{workspaceName}/pipelines/{pipelineName}/executions/{pipelineExecutionId}"),
            [
                new TemplateParam("workspaceName", request.WorkspaceName),
                new TemplateParam("pipelineName", request.PipelineName),
                new TemplateParam("pipelineExecutionId", request.PipelineExecutionId),
            ],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribePipelineExecutionResponse>(),
            DescribePipelineExecutionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Pipeline Execution
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribePipelineExecutionResponse"/> of <see cref="DescribePipelineExecutionError"/> instance.</returns>
    /// <remarks>
    /// Retrieves detailed information about a specific pipeline execution, including the overall execution status and the status of each individual compute node. Use this operation to monitor execution progress and inspect per-node results, environment variables, and error details.
    /// </remarks>
    public Task<ApiResult<DescribePipelineExecutionResponse, DescribePipelineExecutionError>> DescribePipelineExecutionAsResult(DescribePipelineExecutionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/workspaces/{workspaceName}/pipelines/{pipelineName}/executions/{pipelineExecutionId}"),
            [
                new TemplateParam("workspaceName", request.WorkspaceName),
                new TemplateParam("pipelineName", request.PipelineName),
                new TemplateParam("pipelineExecutionId", request.PipelineExecutionId),
            ],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribePipelineExecutionResponse>(),
            DescribePipelineExecutionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Executions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListExecutionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListExecutionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a paginated list of summaries of all executions.
    /// </remarks>
    public Task<ListExecutionsResponse> ListExecutions(ListExecutionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/executions"),
            [],
            [
                new Param("targetResourceType", request.TargetResourceType),
                new Param("targetResourceId", request.TargetResourceId),
                new Param("resolveToResourceType", request.ResolveToResourceType),
                new Param("resolveToResourceId", request.ResolveToResourceId),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
                new Param("actionType", request.ActionType),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListExecutionsResponse>(),
            ListExecutionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Executions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListExecutionsResponse"/> of <see cref="ListExecutionsError"/> instance.</returns>
    /// <remarks>
    /// Retrieves a paginated list of summaries of all executions.
    /// </remarks>
    public Task<ApiResult<ListExecutionsResponse, ListExecutionsError>> ListExecutionsAsResult(ListExecutionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/executions"),
            [],
            [
                new Param("targetResourceType", request.TargetResourceType),
                new Param("targetResourceId", request.TargetResourceId),
                new Param("resolveToResourceType", request.ResolveToResourceType),
                new Param("resolveToResourceId", request.ResolveToResourceId),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
                new Param("actionType", request.ActionType),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListExecutionsResponse>(),
            ListExecutionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Pipeline Executions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListPipelineExecutionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListPipelineExecutionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists pipeline executions for a specific pipeline in a workspace. Supports filtering by state and time range. State can be combined with either startTime or endTime filters. Time range filters are grouped: use startTime filters (startTimeAfter, startTimeBefore) or endTime filters (endTimeAfter, endTimeBefore), but not both. Combining startTime and endTime filters returns an InvalidRequestException. Note: endTime filters only return executions in terminal states, as in-progress executions have no endTime.
    /// </remarks>
    public Task<ListPipelineExecutionsResponse> ListPipelineExecutions(ListPipelineExecutionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/workspaces/{workspaceName}/pipelines/{pipelineName}/executions"),
            [
                new TemplateParam("workspaceName", request.WorkspaceName),
                new TemplateParam("pipelineName", request.PipelineName),
            ],
            [
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
                new Param("state", request.State),
                new Param("startTimeAfter", request.StartTimeAfter?.ToIso8601()),
                new Param("startTimeBefore", request.StartTimeBefore?.ToIso8601()),
                new Param("endTimeAfter", request.EndTimeAfter?.ToIso8601()),
                new Param("endTimeBefore", request.EndTimeBefore?.ToIso8601()),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListPipelineExecutionsResponse>(),
            ListPipelineExecutionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Pipeline Executions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListPipelineExecutionsResponse"/> of <see cref="ListPipelineExecutionsError"/> instance.</returns>
    /// <remarks>
    /// Lists pipeline executions for a specific pipeline in a workspace. Supports filtering by state and time range. State can be combined with either startTime or endTime filters. Time range filters are grouped: use startTime filters (startTimeAfter, startTimeBefore) or endTime filters (endTimeAfter, endTimeBefore), but not both. Combining startTime and endTime filters returns an InvalidRequestException. Note: endTime filters only return executions in terminal states, as in-progress executions have no endTime.
    /// </remarks>
    public Task<ApiResult<ListPipelineExecutionsResponse, ListPipelineExecutionsError>> ListPipelineExecutionsAsResult(ListPipelineExecutionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/workspaces/{workspaceName}/pipelines/{pipelineName}/executions"),
            [
                new TemplateParam("workspaceName", request.WorkspaceName),
                new TemplateParam("pipelineName", request.PipelineName),
            ],
            [
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
                new Param("state", request.State),
                new Param("startTimeAfter", request.StartTimeAfter?.ToIso8601()),
                new Param("startTimeBefore", request.StartTimeBefore?.ToIso8601()),
                new Param("endTimeAfter", request.EndTimeAfter?.ToIso8601()),
                new Param("endTimeBefore", request.EndTimeBefore?.ToIso8601()),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListPipelineExecutionsResponse>(),
            ListPipelineExecutionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Pipeline Execution
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StartPipelineExecutionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StartPipelineExecutionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Starts execution of a pipeline in the specified workspace. Each compute node runs according to the DAG dependency order defined in the pipeline. Nodes without dependencies start immediately, while dependent nodes wait for all upstream nodes to complete successfully. You can provide runtime environment variable overrides that take the highest priority in the environment variable hierarchy, without modifying the pipeline definition.
    /// </remarks>
    public Task<StartPipelineExecutionResponse> StartPipelineExecution(StartPipelineExecutionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/workspaces/{workspaceName}/pipelines/{pipelineName}/executions"),
            [
                new TemplateParam("workspaceName", request.WorkspaceName),
                new TemplateParam("pipelineName", request.PipelineName),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartPipelineExecutionResponse>(),
            StartPipelineExecutionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Pipeline Execution
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="StartPipelineExecutionResponse"/> of <see cref="StartPipelineExecutionError"/> instance.</returns>
    /// <remarks>
    /// Starts execution of a pipeline in the specified workspace. Each compute node runs according to the DAG dependency order defined in the pipeline. Nodes without dependencies start immediately, while dependent nodes wait for all upstream nodes to complete successfully. You can provide runtime environment variable overrides that take the highest priority in the environment variable hierarchy, without modifying the pipeline definition.
    /// </remarks>
    public Task<ApiResult<StartPipelineExecutionResponse, StartPipelineExecutionError>> StartPipelineExecutionAsResult(StartPipelineExecutionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/workspaces/{workspaceName}/pipelines/{pipelineName}/executions"),
            [
                new TemplateParam("workspaceName", request.WorkspaceName),
                new TemplateParam("pipelineName", request.PipelineName),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartPipelineExecutionResponse>(),
            StartPipelineExecutionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
