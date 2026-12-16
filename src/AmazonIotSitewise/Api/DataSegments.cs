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
using AmazonIotSitewise.Requests.DataSegments;

namespace AmazonIotSitewise.Api;

public sealed class DataSegments
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal DataSegments(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Batch Associate Data Segments To Dataset
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BatchAssociateDataSegmentsToDatasetResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="BatchAssociateDataSegmentsToDatasetError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Associates a batch of data segments with a curated dataset. Data segments are time-bounded slices of time series data selected from source session datasets. Data segments that belong to the same time series can't overlap in time, regardless of which dataset they belong to.
    /// </remarks>
    public Task<BatchAssociateDataSegmentsToDatasetResponse> BatchAssociateDataSegmentsToDataset(BatchAssociateDataSegmentsToDatasetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/datasets/{datasetId}/data-segments/associate"),
            [new TemplateParam("datasetId", request.DatasetId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchAssociateDataSegmentsToDatasetResponse>(),
            BatchAssociateDataSegmentsToDatasetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Associate Data Segments To Dataset
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BatchAssociateDataSegmentsToDatasetResponse"/> of <see cref="BatchAssociateDataSegmentsToDatasetError"/> instance.</returns>
    /// <remarks>
    /// Associates a batch of data segments with a curated dataset. Data segments are time-bounded slices of time series data selected from source session datasets. Data segments that belong to the same time series can't overlap in time, regardless of which dataset they belong to.
    /// </remarks>
    public Task<ApiResult<BatchAssociateDataSegmentsToDatasetResponse, BatchAssociateDataSegmentsToDatasetError>> BatchAssociateDataSegmentsToDatasetAsResult(BatchAssociateDataSegmentsToDatasetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/datasets/{datasetId}/data-segments/associate"),
            [new TemplateParam("datasetId", request.DatasetId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchAssociateDataSegmentsToDatasetResponse>(),
            BatchAssociateDataSegmentsToDatasetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Delete Dataset Data Segments
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BatchDeleteDatasetDataSegmentsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="BatchDeleteDatasetDataSegmentsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a batch of data segments from a session dataset. Deleting a data segment deletes the underlying time series data for the segment's time range.
    /// </remarks>
    public Task<BatchDeleteDatasetDataSegmentsResponse> BatchDeleteDatasetDataSegments(BatchDeleteDatasetDataSegmentsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/datasets/{datasetId}/data-segments/batch-delete"),
            [new TemplateParam("datasetId", request.DatasetId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchDeleteDatasetDataSegmentsResponse>(),
            BatchDeleteDatasetDataSegmentsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Delete Dataset Data Segments
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BatchDeleteDatasetDataSegmentsResponse"/> of <see cref="BatchDeleteDatasetDataSegmentsError"/> instance.</returns>
    /// <remarks>
    /// Deletes a batch of data segments from a session dataset. Deleting a data segment deletes the underlying time series data for the segment's time range.
    /// </remarks>
    public Task<ApiResult<BatchDeleteDatasetDataSegmentsResponse, BatchDeleteDatasetDataSegmentsError>> BatchDeleteDatasetDataSegmentsAsResult(BatchDeleteDatasetDataSegmentsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/datasets/{datasetId}/data-segments/batch-delete"),
            [new TemplateParam("datasetId", request.DatasetId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchDeleteDatasetDataSegmentsResponse>(),
            BatchDeleteDatasetDataSegmentsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Disassociate Data Segments From Dataset
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BatchDisassociateDataSegmentsFromDatasetResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="BatchDisassociateDataSegmentsFromDatasetError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Disassociates a batch of data segments from a curated dataset. Disassociating a data segment doesn't delete the underlying data in the source session dataset.
    /// </remarks>
    public Task<BatchDisassociateDataSegmentsFromDatasetResponse> BatchDisassociateDataSegmentsFromDataset(BatchDisassociateDataSegmentsFromDatasetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/datasets/{datasetId}/data-segments/disassociate"),
            [new TemplateParam("datasetId", request.DatasetId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchDisassociateDataSegmentsFromDatasetResponse>(),
            BatchDisassociateDataSegmentsFromDatasetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Disassociate Data Segments From Dataset
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BatchDisassociateDataSegmentsFromDatasetResponse"/> of <see cref="BatchDisassociateDataSegmentsFromDatasetError"/> instance.</returns>
    /// <remarks>
    /// Disassociates a batch of data segments from a curated dataset. Disassociating a data segment doesn't delete the underlying data in the source session dataset.
    /// </remarks>
    public Task<ApiResult<BatchDisassociateDataSegmentsFromDatasetResponse, BatchDisassociateDataSegmentsFromDatasetError>> BatchDisassociateDataSegmentsFromDatasetAsResult(BatchDisassociateDataSegmentsFromDatasetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/datasets/{datasetId}/data-segments/disassociate"),
            [new TemplateParam("datasetId", request.DatasetId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchDisassociateDataSegmentsFromDatasetResponse>(),
            BatchDisassociateDataSegmentsFromDatasetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Dataset Data Segments
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListDatasetDataSegmentsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListDatasetDataSegmentsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a paginated list of data segments associated with a dataset. Use the nextToken parameter to retrieve additional results.
    /// </remarks>
    public Task<ListDatasetDataSegmentsResponse> ListDatasetDataSegments(ListDatasetDataSegmentsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/datasets/{datasetId}/data-segments"),
            [new TemplateParam("datasetId", request.DatasetId)],
            [
                new Param("workspaceName", request.WorkspaceName),
                new Param("datasetVersion", request.DatasetVersion),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListDatasetDataSegmentsResponse>(),
            ListDatasetDataSegmentsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Dataset Data Segments
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListDatasetDataSegmentsResponse"/> of <see cref="ListDatasetDataSegmentsError"/> instance.</returns>
    /// <remarks>
    /// Retrieves a paginated list of data segments associated with a dataset. Use the nextToken parameter to retrieve additional results.
    /// </remarks>
    public Task<ApiResult<ListDatasetDataSegmentsResponse, ListDatasetDataSegmentsError>> ListDatasetDataSegmentsAsResult(ListDatasetDataSegmentsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/datasets/{datasetId}/data-segments"),
            [new TemplateParam("datasetId", request.DatasetId)],
            [
                new Param("workspaceName", request.WorkspaceName),
                new Param("datasetVersion", request.DatasetVersion),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListDatasetDataSegmentsResponse>(),
            ListDatasetDataSegmentsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
