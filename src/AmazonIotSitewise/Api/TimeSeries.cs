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
using AmazonIotSitewise.Requests.TimeSeries;

namespace AmazonIotSitewise.Api;

public sealed class TimeSeries
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal TimeSeries(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Associate Time Series To Asset Property
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AssociateTimeSeriesToAssetPropertyError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Associates a time series (data stream) with an asset property.
    /// </remarks>
    public Task<string> AssociateTimeSeriesToAssetProperty(AssociateTimeSeriesToAssetPropertyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/timeseries/associate"),
            [],
            [
                new Param("alias", request.Alias),
                new Param("assetId", request.AssetId),
                new Param("propertyId", request.PropertyId),
            ],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            AssociateTimeSeriesToAssetPropertyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Associate Time Series To Asset Property
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="AssociateTimeSeriesToAssetPropertyError"/> instance.</returns>
    /// <remarks>
    /// Associates a time series (data stream) with an asset property.
    /// </remarks>
    public Task<ApiResult<string, AssociateTimeSeriesToAssetPropertyError>> AssociateTimeSeriesToAssetPropertyAsResult(AssociateTimeSeriesToAssetPropertyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/timeseries/associate"),
            [],
            [
                new Param("alias", request.Alias),
                new Param("assetId", request.AssetId),
                new Param("propertyId", request.PropertyId),
            ],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            AssociateTimeSeriesToAssetPropertyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Time Series
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteTimeSeriesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a time series (data stream). If you delete a time series that's associated with an asset property, the asset property still exists, but the time series will no longer be associated with this asset property. You can't delete a time series until all of its data segments have been deleted from session datasets. To identify a time series, do one of the following: If the time series isn't associated with an asset property, specify the alias of the time series. If the time series is associated with an asset property, specify one of the following: The alias of the time series. The assetId and propertyId that identifies the asset property.
    /// </remarks>
    public Task<string> DeleteTimeSeries(DeleteTimeSeriesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/timeseries/delete"),
            [],
            [
                new Param("alias", request.Alias),
                new Param("assetId", request.AssetId),
                new Param("propertyId", request.PropertyId),
                new Param("workspaceName", request.WorkspaceName),
            ],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            DeleteTimeSeriesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Time Series
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="DeleteTimeSeriesError"/> instance.</returns>
    /// <remarks>
    /// Deletes a time series (data stream). If you delete a time series that's associated with an asset property, the asset property still exists, but the time series will no longer be associated with this asset property. You can't delete a time series until all of its data segments have been deleted from session datasets. To identify a time series, do one of the following: If the time series isn't associated with an asset property, specify the alias of the time series. If the time series is associated with an asset property, specify one of the following: The alias of the time series. The assetId and propertyId that identifies the asset property.
    /// </remarks>
    public Task<ApiResult<string, DeleteTimeSeriesError>> DeleteTimeSeriesAsResult(DeleteTimeSeriesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/timeseries/delete"),
            [],
            [
                new Param("alias", request.Alias),
                new Param("assetId", request.AssetId),
                new Param("propertyId", request.PropertyId),
                new Param("workspaceName", request.WorkspaceName),
            ],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            DeleteTimeSeriesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Time Series
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeTimeSeriesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeTimeSeriesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves information about a time series (data stream). To identify a time series, do one of the following: If the time series isn't associated with an asset property, specify the alias of the time series. If the time series is associated with an asset property, specify one of the following: The alias of the time series. The assetId and propertyId that identifies the asset property.
    /// </remarks>
    public Task<DescribeTimeSeriesResponse> DescribeTimeSeries(DescribeTimeSeriesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/timeseries/describe"),
            [],
            [
                new Param("alias", request.Alias),
                new Param("assetId", request.AssetId),
                new Param("propertyId", request.PropertyId),
                new Param("workspaceName", request.WorkspaceName),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeTimeSeriesResponse>(),
            DescribeTimeSeriesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Time Series
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeTimeSeriesResponse"/> of <see cref="DescribeTimeSeriesError"/> instance.</returns>
    /// <remarks>
    /// Retrieves information about a time series (data stream). To identify a time series, do one of the following: If the time series isn't associated with an asset property, specify the alias of the time series. If the time series is associated with an asset property, specify one of the following: The alias of the time series. The assetId and propertyId that identifies the asset property.
    /// </remarks>
    public Task<ApiResult<DescribeTimeSeriesResponse, DescribeTimeSeriesError>> DescribeTimeSeriesAsResult(DescribeTimeSeriesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/timeseries/describe"),
            [],
            [
                new Param("alias", request.Alias),
                new Param("assetId", request.AssetId),
                new Param("propertyId", request.PropertyId),
                new Param("workspaceName", request.WorkspaceName),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeTimeSeriesResponse>(),
            DescribeTimeSeriesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disassociate Time Series From Asset Property
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DisassociateTimeSeriesFromAssetPropertyError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Disassociates a time series (data stream) from an asset property.
    /// </remarks>
    public Task<string> DisassociateTimeSeriesFromAssetProperty(DisassociateTimeSeriesFromAssetPropertyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/timeseries/disassociate"),
            [],
            [
                new Param("alias", request.Alias),
                new Param("assetId", request.AssetId),
                new Param("propertyId", request.PropertyId),
            ],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            DisassociateTimeSeriesFromAssetPropertyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disassociate Time Series From Asset Property
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="DisassociateTimeSeriesFromAssetPropertyError"/> instance.</returns>
    /// <remarks>
    /// Disassociates a time series (data stream) from an asset property.
    /// </remarks>
    public Task<ApiResult<string, DisassociateTimeSeriesFromAssetPropertyError>> DisassociateTimeSeriesFromAssetPropertyAsResult(DisassociateTimeSeriesFromAssetPropertyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/timeseries/disassociate"),
            [],
            [
                new Param("alias", request.Alias),
                new Param("assetId", request.AssetId),
                new Param("propertyId", request.PropertyId),
            ],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            DisassociateTimeSeriesFromAssetPropertyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Time Series
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListTimeSeriesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListTimeSeriesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a paginated list of time series (data streams).
    /// </remarks>
    public Task<ListTimeSeriesResponse> ListTimeSeries(ListTimeSeriesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/timeseries"),
            [],
            [
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
                new Param("assetId", request.AssetId),
                new Param("aliasPrefix", request.AliasPrefix),
                new Param("timeSeriesType", request.TimeSeriesType),
                new Param("workspaceName", request.WorkspaceName),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListTimeSeriesResponse>(),
            ListTimeSeriesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Time Series
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListTimeSeriesResponse"/> of <see cref="ListTimeSeriesError"/> instance.</returns>
    /// <remarks>
    /// Retrieves a paginated list of time series (data streams).
    /// </remarks>
    public Task<ApiResult<ListTimeSeriesResponse, ListTimeSeriesError>> ListTimeSeriesAsResult(ListTimeSeriesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/timeseries"),
            [],
            [
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
                new Param("assetId", request.AssetId),
                new Param("aliasPrefix", request.AliasPrefix),
                new Param("timeSeriesType", request.TimeSeriesType),
                new Param("workspaceName", request.WorkspaceName),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListTimeSeriesResponse>(),
            ListTimeSeriesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
