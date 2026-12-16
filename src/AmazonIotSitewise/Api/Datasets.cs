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
using AmazonIotSitewise.Requests.Datasets;

namespace AmazonIotSitewise.Api;

public sealed class Datasets
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Datasets(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Dataset
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateDatasetResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateDatasetError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a dataset. Session and curated datasets are created in a workspace. A session dataset contains data segments of time series data, and a curated dataset curates data segments selected from source session datasets. A dataset that connects to an external datasource is created outside of a workspace.
    /// </remarks>
    public Task<CreateDatasetResponse> CreateDataset(CreateDatasetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/datasets"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateDatasetResponse>(),
            CreateDatasetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Dataset
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateDatasetResponse"/> of <see cref="CreateDatasetError"/> instance.</returns>
    /// <remarks>
    /// Creates a dataset. Session and curated datasets are created in a workspace. A session dataset contains data segments of time series data, and a curated dataset curates data segments selected from source session datasets. A dataset that connects to an external datasource is created outside of a workspace.
    /// </remarks>
    public Task<ApiResult<CreateDatasetResponse, CreateDatasetError>> CreateDatasetAsResult(CreateDatasetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/datasets"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateDatasetResponse>(),
            CreateDatasetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Dataset
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteDatasetResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteDatasetError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a dataset. This can't be undone. Deleting a session dataset also deletes the underlying time series data in the session. You can't delete a session dataset while a curated dataset references its data segments. First delete the curated dataset or disassociate the data segments. Deleting a curated dataset doesn't delete the underlying data in the source session datasets.
    /// </remarks>
    public Task<DeleteDatasetResponse> DeleteDataset(DeleteDatasetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/datasets/{datasetId}"),
            [new TemplateParam("datasetId", request.DatasetId)],
            [new Param("workspaceName", request.WorkspaceName), new Param("clientToken", request.ClientToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteDatasetResponse>(),
            DeleteDatasetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Dataset
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeleteDatasetResponse"/> of <see cref="DeleteDatasetError"/> instance.</returns>
    /// <remarks>
    /// Deletes a dataset. This can't be undone. Deleting a session dataset also deletes the underlying time series data in the session. You can't delete a session dataset while a curated dataset references its data segments. First delete the curated dataset or disassociate the data segments. Deleting a curated dataset doesn't delete the underlying data in the source session datasets.
    /// </remarks>
    public Task<ApiResult<DeleteDatasetResponse, DeleteDatasetError>> DeleteDatasetAsResult(DeleteDatasetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/datasets/{datasetId}"),
            [new TemplateParam("datasetId", request.DatasetId)],
            [new Param("workspaceName", request.WorkspaceName), new Param("clientToken", request.ClientToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteDatasetResponse>(),
            DeleteDatasetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Dataset
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeDatasetResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeDatasetError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves information about a dataset.
    /// </remarks>
    public Task<DescribeDatasetResponse> DescribeDataset(DescribeDatasetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/datasets/{datasetId}"),
            [new TemplateParam("datasetId", request.DatasetId)],
            [new Param("workspaceName", request.WorkspaceName), new Param("datasetVersion", request.DatasetVersion)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeDatasetResponse>(),
            DescribeDatasetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Dataset
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeDatasetResponse"/> of <see cref="DescribeDatasetError"/> instance.</returns>
    /// <remarks>
    /// Retrieves information about a dataset.
    /// </remarks>
    public Task<ApiResult<DescribeDatasetResponse, DescribeDatasetError>> DescribeDatasetAsResult(DescribeDatasetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/datasets/{datasetId}"),
            [new TemplateParam("datasetId", request.DatasetId)],
            [new Param("workspaceName", request.WorkspaceName), new Param("datasetVersion", request.DatasetVersion)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeDatasetResponse>(),
            DescribeDatasetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Datasets
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListDatasetsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListDatasetsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a paginated list of datasets for a specific target resource.
    /// </remarks>
    public Task<ListDatasetsResponse> ListDatasets(ListDatasetsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/datasets"),
            [],
            [
                new Param("sourceType", request.SourceType),
                new Param("workspaceName", request.WorkspaceName),
                new Param("datasetType", request.DatasetType),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListDatasetsResponse>(),
            ListDatasetsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Datasets
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListDatasetsResponse"/> of <see cref="ListDatasetsError"/> instance.</returns>
    /// <remarks>
    /// Retrieves a paginated list of datasets for a specific target resource.
    /// </remarks>
    public Task<ApiResult<ListDatasetsResponse, ListDatasetsError>> ListDatasetsAsResult(ListDatasetsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/datasets"),
            [],
            [
                new Param("sourceType", request.SourceType),
                new Param("workspaceName", request.WorkspaceName),
                new Param("datasetType", request.DatasetType),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListDatasetsResponse>(),
            ListDatasetsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Dataset
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateDatasetResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateDatasetError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates a dataset.
    /// </remarks>
    public Task<UpdateDatasetResponse> UpdateDataset(UpdateDatasetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/datasets/{datasetId}"),
            [new TemplateParam("datasetId", request.DatasetId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateDatasetResponse>(),
            UpdateDatasetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Dataset
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateDatasetResponse"/> of <see cref="UpdateDatasetError"/> instance.</returns>
    /// <remarks>
    /// Updates a dataset.
    /// </remarks>
    public Task<ApiResult<UpdateDatasetResponse, UpdateDatasetError>> UpdateDatasetAsResult(UpdateDatasetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/datasets/{datasetId}"),
            [new TemplateParam("datasetId", request.DatasetId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateDatasetResponse>(),
            UpdateDatasetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
