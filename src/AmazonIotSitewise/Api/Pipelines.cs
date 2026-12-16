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
using AmazonIotSitewise.Requests.Pipelines;

namespace AmazonIotSitewise.Api;

public sealed class Pipelines
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Pipelines(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Pipeline
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreatePipelineResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreatePipelineError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new pipeline in the specified workspace. A pipeline defines a directed acyclic graph (DAG) of compute nodes, where each node references a task and can declare dependencies on other nodes. Cyclic dependencies are not allowed. Nodes without dependencies run in parallel, while nodes with dependencies wait for all upstream nodes to complete successfully before starting. You can set environment variables at the pipeline level that are shared across all compute nodes, and override them at the individual compute node level.
    /// </remarks>
    public Task<CreatePipelineResponse> CreatePipeline(CreatePipelineRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/workspaces/{workspaceName}/pipelines"),
            [new TemplateParam("workspaceName", request.WorkspaceName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreatePipelineResponse>(),
            CreatePipelineError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Pipeline
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreatePipelineResponse"/> of <see cref="CreatePipelineError"/> instance.</returns>
    /// <remarks>
    /// Creates a new pipeline in the specified workspace. A pipeline defines a directed acyclic graph (DAG) of compute nodes, where each node references a task and can declare dependencies on other nodes. Cyclic dependencies are not allowed. Nodes without dependencies run in parallel, while nodes with dependencies wait for all upstream nodes to complete successfully before starting. You can set environment variables at the pipeline level that are shared across all compute nodes, and override them at the individual compute node level.
    /// </remarks>
    public Task<ApiResult<CreatePipelineResponse, CreatePipelineError>> CreatePipelineAsResult(CreatePipelineRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/workspaces/{workspaceName}/pipelines"),
            [new TemplateParam("workspaceName", request.WorkspaceName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreatePipelineResponse>(),
            CreatePipelineError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Pipeline
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeletePipelineResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeletePipelineError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a pipeline from the specified workspace. A pipeline cannot be deleted if it has any active executions. Wait for all executions to complete before attempting to delete the pipeline, or use CancelPipelineExecution to stop a running execution.
    /// </remarks>
    public Task<DeletePipelineResponse> DeletePipeline(DeletePipelineRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/workspaces/{workspaceName}/pipelines/{pipelineName}"),
            [
                new TemplateParam("workspaceName", request.WorkspaceName),
                new TemplateParam("pipelineName", request.PipelineName),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeletePipelineResponse>(),
            DeletePipelineError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Pipeline
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeletePipelineResponse"/> of <see cref="DeletePipelineError"/> instance.</returns>
    /// <remarks>
    /// Deletes a pipeline from the specified workspace. A pipeline cannot be deleted if it has any active executions. Wait for all executions to complete before attempting to delete the pipeline, or use CancelPipelineExecution to stop a running execution.
    /// </remarks>
    public Task<ApiResult<DeletePipelineResponse, DeletePipelineError>> DeletePipelineAsResult(DeletePipelineRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/workspaces/{workspaceName}/pipelines/{pipelineName}"),
            [
                new TemplateParam("workspaceName", request.WorkspaceName),
                new TemplateParam("pipelineName", request.PipelineName),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeletePipelineResponse>(),
            DeletePipelineError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Pipeline
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribePipelineResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribePipelineError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves detailed information about a specific pipeline in a workspace.
    /// </remarks>
    public Task<DescribePipelineResponse> DescribePipeline(DescribePipelineRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/workspaces/{workspaceName}/pipelines/{pipelineName}"),
            [
                new TemplateParam("workspaceName", request.WorkspaceName),
                new TemplateParam("pipelineName", request.PipelineName),
            ],
            [new Param("version", request.Version)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribePipelineResponse>(),
            DescribePipelineError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Pipeline
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribePipelineResponse"/> of <see cref="DescribePipelineError"/> instance.</returns>
    /// <remarks>
    /// Retrieves detailed information about a specific pipeline in a workspace.
    /// </remarks>
    public Task<ApiResult<DescribePipelineResponse, DescribePipelineError>> DescribePipelineAsResult(DescribePipelineRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/workspaces/{workspaceName}/pipelines/{pipelineName}"),
            [
                new TemplateParam("workspaceName", request.WorkspaceName),
                new TemplateParam("pipelineName", request.PipelineName),
            ],
            [new Param("version", request.Version)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribePipelineResponse>(),
            DescribePipelineError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Pipelines
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListPipelinesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListPipelinesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists pipelines in a workspace. To get complete details about a pipeline, use DescribePipeline.
    /// </remarks>
    public Task<ListPipelinesResponse> ListPipelines(ListPipelinesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/workspaces/{workspaceName}/pipelines"),
            [new TemplateParam("workspaceName", request.WorkspaceName)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListPipelinesResponse>(),
            ListPipelinesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Pipelines
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListPipelinesResponse"/> of <see cref="ListPipelinesError"/> instance.</returns>
    /// <remarks>
    /// Lists pipelines in a workspace. To get complete details about a pipeline, use DescribePipeline.
    /// </remarks>
    public Task<ApiResult<ListPipelinesResponse, ListPipelinesError>> ListPipelinesAsResult(ListPipelinesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/workspaces/{workspaceName}/pipelines"),
            [new TemplateParam("workspaceName", request.WorkspaceName)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListPipelinesResponse>(),
            ListPipelinesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Pipeline
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdatePipelineResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdatePipelineError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates an existing pipeline in the specified workspace. Only the fields provided in the request are updated; fields not included in the request are preserved unchanged. You can update the pipeline description, environment variables, and the list of compute nodes independently.
    /// </remarks>
    public Task<UpdatePipelineResponse> UpdatePipeline(UpdatePipelineRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/workspaces/{workspaceName}/pipelines/{pipelineName}"),
            [
                new TemplateParam("workspaceName", request.WorkspaceName),
                new TemplateParam("pipelineName", request.PipelineName),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdatePipelineResponse>(),
            UpdatePipelineError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Pipeline
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdatePipelineResponse"/> of <see cref="UpdatePipelineError"/> instance.</returns>
    /// <remarks>
    /// Updates an existing pipeline in the specified workspace. Only the fields provided in the request are updated; fields not included in the request are preserved unchanged. You can update the pipeline description, environment variables, and the list of compute nodes independently.
    /// </remarks>
    public Task<ApiResult<UpdatePipelineResponse, UpdatePipelineError>> UpdatePipelineAsResult(UpdatePipelineRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/workspaces/{workspaceName}/pipelines/{pipelineName}"),
            [
                new TemplateParam("workspaceName", request.WorkspaceName),
                new TemplateParam("pipelineName", request.PipelineName),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdatePipelineResponse>(),
            UpdatePipelineError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
