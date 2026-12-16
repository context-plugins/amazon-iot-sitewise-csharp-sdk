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
using AmazonIotSitewise.Requests.ComputationModels;

namespace AmazonIotSitewise.Api;

public sealed class ComputationModels
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal ComputationModels(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Computation Model
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateComputationModelResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateComputationModelError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create a computation model with a configuration and data binding.
    /// </remarks>
    public Task<CreateComputationModelResponse> CreateComputationModel(CreateComputationModelRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/computation-models"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateComputationModelResponse>(),
            CreateComputationModelError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Computation Model
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateComputationModelResponse"/> of <see cref="CreateComputationModelError"/> instance.</returns>
    /// <remarks>
    /// Create a computation model with a configuration and data binding.
    /// </remarks>
    public Task<ApiResult<CreateComputationModelResponse, CreateComputationModelError>> CreateComputationModelAsResult(CreateComputationModelRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/computation-models"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateComputationModelResponse>(),
            CreateComputationModelError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Computation Model
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteComputationModelResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteComputationModelError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a computation model. This action can't be undone.
    /// </remarks>
    public Task<DeleteComputationModelResponse> DeleteComputationModel(DeleteComputationModelRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/computation-models/{computationModelId}"),
            [new TemplateParam("computationModelId", request.ComputationModelId)],
            [new Param("clientToken", request.ClientToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteComputationModelResponse>(),
            DeleteComputationModelError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Computation Model
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeleteComputationModelResponse"/> of <see cref="DeleteComputationModelError"/> instance.</returns>
    /// <remarks>
    /// Deletes a computation model. This action can't be undone.
    /// </remarks>
    public Task<ApiResult<DeleteComputationModelResponse, DeleteComputationModelError>> DeleteComputationModelAsResult(DeleteComputationModelRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/computation-models/{computationModelId}"),
            [new TemplateParam("computationModelId", request.ComputationModelId)],
            [new Param("clientToken", request.ClientToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteComputationModelResponse>(),
            DeleteComputationModelError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Computation Model
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeComputationModelResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeComputationModelError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves information about a computation model.
    /// </remarks>
    public Task<DescribeComputationModelResponse> DescribeComputationModel(DescribeComputationModelRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/computation-models/{computationModelId}"),
            [new TemplateParam("computationModelId", request.ComputationModelId)],
            [new Param("computationModelVersion", request.ComputationModelVersion)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeComputationModelResponse>(),
            DescribeComputationModelError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Computation Model
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeComputationModelResponse"/> of <see cref="DescribeComputationModelError"/> instance.</returns>
    /// <remarks>
    /// Retrieves information about a computation model.
    /// </remarks>
    public Task<ApiResult<DescribeComputationModelResponse, DescribeComputationModelError>> DescribeComputationModelAsResult(DescribeComputationModelRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/computation-models/{computationModelId}"),
            [new TemplateParam("computationModelId", request.ComputationModelId)],
            [new Param("computationModelVersion", request.ComputationModelVersion)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeComputationModelResponse>(),
            DescribeComputationModelError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Computation Model Data Binding Usages
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListComputationModelDataBindingUsagesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListComputationModelDataBindingUsagesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all data binding usages for computation models. This allows to identify where specific data bindings are being utilized across the computation models. This track dependencies between data sources and computation models.
    /// </remarks>
    public Task<ListComputationModelDataBindingUsagesResponse> ListComputationModelDataBindingUsages(ListComputationModelDataBindingUsagesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/computation-models/data-binding-usages"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListComputationModelDataBindingUsagesResponse>(),
            ListComputationModelDataBindingUsagesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Computation Model Data Binding Usages
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListComputationModelDataBindingUsagesResponse"/> of <see cref="ListComputationModelDataBindingUsagesError"/> instance.</returns>
    /// <remarks>
    /// Lists all data binding usages for computation models. This allows to identify where specific data bindings are being utilized across the computation models. This track dependencies between data sources and computation models.
    /// </remarks>
    public Task<ApiResult<ListComputationModelDataBindingUsagesResponse, ListComputationModelDataBindingUsagesError>> ListComputationModelDataBindingUsagesAsResult(ListComputationModelDataBindingUsagesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/computation-models/data-binding-usages"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListComputationModelDataBindingUsagesResponse>(),
            ListComputationModelDataBindingUsagesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Computation Models
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListComputationModelsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListComputationModelsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a paginated list of summaries of all computation models.
    /// </remarks>
    public Task<ListComputationModelsResponse> ListComputationModels(ListComputationModelsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/computation-models"),
            [],
            [
                new Param("computationModelType", request.ComputationModelType),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListComputationModelsResponse>(),
            ListComputationModelsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Computation Models
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListComputationModelsResponse"/> of <see cref="ListComputationModelsError"/> instance.</returns>
    /// <remarks>
    /// Retrieves a paginated list of summaries of all computation models.
    /// </remarks>
    public Task<ApiResult<ListComputationModelsResponse, ListComputationModelsError>> ListComputationModelsAsResult(ListComputationModelsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/computation-models"),
            [],
            [
                new Param("computationModelType", request.ComputationModelType),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListComputationModelsResponse>(),
            ListComputationModelsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Computation Model
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateComputationModelResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateComputationModelError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the computation model.
    /// </remarks>
    public Task<UpdateComputationModelResponse> UpdateComputationModel(UpdateComputationModelRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/computation-models/{computationModelId}"),
            [new TemplateParam("computationModelId", request.ComputationModelId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateComputationModelResponse>(),
            UpdateComputationModelError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Computation Model
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateComputationModelResponse"/> of <see cref="UpdateComputationModelError"/> instance.</returns>
    /// <remarks>
    /// Updates the computation model.
    /// </remarks>
    public Task<ApiResult<UpdateComputationModelResponse, UpdateComputationModelError>> UpdateComputationModelAsResult(UpdateComputationModelRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/computation-models/{computationModelId}"),
            [new TemplateParam("computationModelId", request.ComputationModelId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateComputationModelResponse>(),
            UpdateComputationModelError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
