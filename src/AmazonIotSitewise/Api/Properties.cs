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
using AmazonIotSitewise.Requests.Properties;

namespace AmazonIotSitewise.Api;

public sealed class Properties
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Properties(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Batch Get Asset Property Aggregates
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BatchGetAssetPropertyAggregatesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="BatchGetAssetPropertyAggregatesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets aggregated values (for example, average, minimum, and maximum) for one or more asset properties. For more information, see Querying aggregates in the IoT SiteWise User Guide.
    /// </remarks>
    public Task<BatchGetAssetPropertyAggregatesResponse> BatchGetAssetPropertyAggregates(BatchGetAssetPropertyAggregatesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/properties/batch/aggregates"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchGetAssetPropertyAggregatesResponse>(),
            BatchGetAssetPropertyAggregatesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Get Asset Property Aggregates
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BatchGetAssetPropertyAggregatesResponse"/> of <see cref="BatchGetAssetPropertyAggregatesError"/> instance.</returns>
    /// <remarks>
    /// Gets aggregated values (for example, average, minimum, and maximum) for one or more asset properties. For more information, see Querying aggregates in the IoT SiteWise User Guide.
    /// </remarks>
    public Task<ApiResult<BatchGetAssetPropertyAggregatesResponse, BatchGetAssetPropertyAggregatesError>> BatchGetAssetPropertyAggregatesAsResult(BatchGetAssetPropertyAggregatesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/properties/batch/aggregates"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchGetAssetPropertyAggregatesResponse>(),
            BatchGetAssetPropertyAggregatesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Get Asset Property Value
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BatchGetAssetPropertyValueResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="BatchGetAssetPropertyValueError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets the current value for one or more asset properties. For more information, see Querying current values in the IoT SiteWise User Guide.
    /// </remarks>
    public Task<BatchGetAssetPropertyValueResponse> BatchGetAssetPropertyValue(BatchGetAssetPropertyValueRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/properties/batch/latest"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchGetAssetPropertyValueResponse>(),
            BatchGetAssetPropertyValueError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Get Asset Property Value
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BatchGetAssetPropertyValueResponse"/> of <see cref="BatchGetAssetPropertyValueError"/> instance.</returns>
    /// <remarks>
    /// Gets the current value for one or more asset properties. For more information, see Querying current values in the IoT SiteWise User Guide.
    /// </remarks>
    public Task<ApiResult<BatchGetAssetPropertyValueResponse, BatchGetAssetPropertyValueError>> BatchGetAssetPropertyValueAsResult(BatchGetAssetPropertyValueRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/properties/batch/latest"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchGetAssetPropertyValueResponse>(),
            BatchGetAssetPropertyValueError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Get Asset Property Value History
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BatchGetAssetPropertyValueHistoryResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="BatchGetAssetPropertyValueHistoryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets the historical values for one or more asset properties. For more information, see Querying historical values in the IoT SiteWise User Guide.
    /// </remarks>
    public Task<BatchGetAssetPropertyValueHistoryResponse> BatchGetAssetPropertyValueHistory(BatchGetAssetPropertyValueHistoryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/properties/batch/history"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchGetAssetPropertyValueHistoryResponse>(),
            BatchGetAssetPropertyValueHistoryError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Get Asset Property Value History
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BatchGetAssetPropertyValueHistoryResponse"/> of <see cref="BatchGetAssetPropertyValueHistoryError"/> instance.</returns>
    /// <remarks>
    /// Gets the historical values for one or more asset properties. For more information, see Querying historical values in the IoT SiteWise User Guide.
    /// </remarks>
    public Task<ApiResult<BatchGetAssetPropertyValueHistoryResponse, BatchGetAssetPropertyValueHistoryError>> BatchGetAssetPropertyValueHistoryAsResult(BatchGetAssetPropertyValueHistoryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/properties/batch/history"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchGetAssetPropertyValueHistoryResponse>(),
            BatchGetAssetPropertyValueHistoryError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Put Asset Property Value
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BatchPutAssetPropertyValueResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="BatchPutAssetPropertyValueError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Sends a list of asset property values to IoT SiteWise. Each value is a timestamp-quality-value (TQV) data point. For more information, see Ingesting data using the API in the IoT SiteWise User Guide. To identify an asset property, you must specify one of the following: The assetId and propertyId of an asset property. A propertyAlias, which is a data stream alias (for example, /company/windfarm/3/turbine/7/temperature). To define an asset property's alias, see UpdateAssetProperty. With respect to Unix epoch time, IoT SiteWise accepts only TQVs that have a timestamp of no more than 7 days in the past and no more than 10 minutes in the future. IoT SiteWise rejects timestamps outside of the inclusive range of [-7 days, +10 minutes] and returns a TimestampOutOfRangeException error. For each asset property, IoT SiteWise overwrites TQVs with duplicate timestamps unless the newer TQV has a different quality. For example, if you store a TQV {T1, GOOD, V1}, then storing {T1, GOOD, V2} replaces the existing TQV. IoT SiteWise authorizes access to each BatchPutAssetPropertyValue entry individually. For more information, see BatchPutAssetPropertyValue authorization in the IoT SiteWise User Guide
    /// </remarks>
    public Task<BatchPutAssetPropertyValueResponse> BatchPutAssetPropertyValue(BatchPutAssetPropertyValueRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/properties"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchPutAssetPropertyValueResponse>(),
            BatchPutAssetPropertyValueError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Put Asset Property Value
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BatchPutAssetPropertyValueResponse"/> of <see cref="BatchPutAssetPropertyValueError"/> instance.</returns>
    /// <remarks>
    /// Sends a list of asset property values to IoT SiteWise. Each value is a timestamp-quality-value (TQV) data point. For more information, see Ingesting data using the API in the IoT SiteWise User Guide. To identify an asset property, you must specify one of the following: The assetId and propertyId of an asset property. A propertyAlias, which is a data stream alias (for example, /company/windfarm/3/turbine/7/temperature). To define an asset property's alias, see UpdateAssetProperty. With respect to Unix epoch time, IoT SiteWise accepts only TQVs that have a timestamp of no more than 7 days in the past and no more than 10 minutes in the future. IoT SiteWise rejects timestamps outside of the inclusive range of [-7 days, +10 minutes] and returns a TimestampOutOfRangeException error. For each asset property, IoT SiteWise overwrites TQVs with duplicate timestamps unless the newer TQV has a different quality. For example, if you store a TQV {T1, GOOD, V1}, then storing {T1, GOOD, V2} replaces the existing TQV. IoT SiteWise authorizes access to each BatchPutAssetPropertyValue entry individually. For more information, see BatchPutAssetPropertyValue authorization in the IoT SiteWise User Guide
    /// </remarks>
    public Task<ApiResult<BatchPutAssetPropertyValueResponse, BatchPutAssetPropertyValueError>> BatchPutAssetPropertyValueAsResult(BatchPutAssetPropertyValueRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/properties"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchPutAssetPropertyValueResponse>(),
            BatchPutAssetPropertyValueError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Asset Property
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeAssetPropertyResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeAssetProperty2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves information about an asset property. When you call this operation for an attribute property, this response includes the default attribute value that you define in the asset model. If you update the default value in the model, this operation's response includes the new default value. This operation doesn't return the value of the asset property. To get the value of an asset property, use GetAssetPropertyValue.
    /// </remarks>
    public Task<DescribeAssetPropertyResponse> DescribeAssetProperty2(DescribeAssetProperty2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/assets/{assetId}/properties/{propertyId}"),
            [new TemplateParam("assetId", request.AssetId), new TemplateParam("propertyId", request.PropertyId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeAssetPropertyResponse>(),
            DescribeAssetProperty2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Asset Property
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeAssetPropertyResponse"/> of <see cref="DescribeAssetProperty2Error"/> instance.</returns>
    /// <remarks>
    /// Retrieves information about an asset property. When you call this operation for an attribute property, this response includes the default attribute value that you define in the asset model. If you update the default value in the model, this operation's response includes the new default value. This operation doesn't return the value of the asset property. To get the value of an asset property, use GetAssetPropertyValue.
    /// </remarks>
    public Task<ApiResult<DescribeAssetPropertyResponse, DescribeAssetProperty2Error>> DescribeAssetProperty2AsResult(DescribeAssetProperty2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/assets/{assetId}/properties/{propertyId}"),
            [new TemplateParam("assetId", request.AssetId), new TemplateParam("propertyId", request.PropertyId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeAssetPropertyResponse>(),
            DescribeAssetProperty2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Asset Property Aggregates
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetAssetPropertyAggregatesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAssetPropertyAggregatesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets aggregated values for an asset property. For more information, see Querying aggregates in the IoT SiteWise User Guide. To identify an asset property, you must specify one of the following: The assetId and propertyId of an asset property. A propertyAlias, which is a data stream alias (for example, /company/windfarm/3/turbine/7/temperature). To define an asset property's alias, see UpdateAssetProperty.
    /// </remarks>
    public Task<GetAssetPropertyAggregatesResponse> GetAssetPropertyAggregates(GetAssetPropertyAggregatesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/properties/aggregates"),
            [],
            [
                new Param("aggregateTypes", request.AggregateTypes),
                new Param("resolution", request.Resolution),
                new Param("startDate", request.StartDate.ToIso8601()),
                new Param("endDate", request.EndDate.ToIso8601()),
                new Param("assetId", request.AssetId),
                new Param("propertyId", request.PropertyId),
                new Param("propertyAlias", request.PropertyAlias),
                new Param("qualities", request.Qualities),
                new Param("timeOrdering", request.TimeOrdering),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetAssetPropertyAggregatesResponse>(),
            GetAssetPropertyAggregatesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Asset Property Aggregates
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetAssetPropertyAggregatesResponse"/> of <see cref="GetAssetPropertyAggregatesError"/> instance.</returns>
    /// <remarks>
    /// Gets aggregated values for an asset property. For more information, see Querying aggregates in the IoT SiteWise User Guide. To identify an asset property, you must specify one of the following: The assetId and propertyId of an asset property. A propertyAlias, which is a data stream alias (for example, /company/windfarm/3/turbine/7/temperature). To define an asset property's alias, see UpdateAssetProperty.
    /// </remarks>
    public Task<ApiResult<GetAssetPropertyAggregatesResponse, GetAssetPropertyAggregatesError>> GetAssetPropertyAggregatesAsResult(GetAssetPropertyAggregatesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/properties/aggregates"),
            [],
            [
                new Param("aggregateTypes", request.AggregateTypes),
                new Param("resolution", request.Resolution),
                new Param("startDate", request.StartDate.ToIso8601()),
                new Param("endDate", request.EndDate.ToIso8601()),
                new Param("assetId", request.AssetId),
                new Param("propertyId", request.PropertyId),
                new Param("propertyAlias", request.PropertyAlias),
                new Param("qualities", request.Qualities),
                new Param("timeOrdering", request.TimeOrdering),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetAssetPropertyAggregatesResponse>(),
            GetAssetPropertyAggregatesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Asset Property Value
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetAssetPropertyValueResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAssetPropertyValueError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets an asset property's current value. For more information, see Querying current values in the IoT SiteWise User Guide. To identify an asset property, you must specify one of the following: The assetId and propertyId of an asset property. A propertyAlias, which is a data stream alias (for example, /company/windfarm/3/turbine/7/temperature). To define an asset property's alias, see UpdateAssetProperty.
    /// </remarks>
    public Task<GetAssetPropertyValueResponse> GetAssetPropertyValue(GetAssetPropertyValueRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/properties/latest"),
            [],
            [
                new Param("assetId", request.AssetId),
                new Param("propertyId", request.PropertyId),
                new Param("propertyAlias", request.PropertyAlias),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetAssetPropertyValueResponse>(),
            GetAssetPropertyValueError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Asset Property Value
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetAssetPropertyValueResponse"/> of <see cref="GetAssetPropertyValueError"/> instance.</returns>
    /// <remarks>
    /// Gets an asset property's current value. For more information, see Querying current values in the IoT SiteWise User Guide. To identify an asset property, you must specify one of the following: The assetId and propertyId of an asset property. A propertyAlias, which is a data stream alias (for example, /company/windfarm/3/turbine/7/temperature). To define an asset property's alias, see UpdateAssetProperty.
    /// </remarks>
    public Task<ApiResult<GetAssetPropertyValueResponse, GetAssetPropertyValueError>> GetAssetPropertyValueAsResult(GetAssetPropertyValueRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/properties/latest"),
            [],
            [
                new Param("assetId", request.AssetId),
                new Param("propertyId", request.PropertyId),
                new Param("propertyAlias", request.PropertyAlias),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetAssetPropertyValueResponse>(),
            GetAssetPropertyValueError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Asset Property Value History
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetAssetPropertyValueHistoryResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAssetPropertyValueHistoryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets the history of an asset property's values. For more information, see Querying historical values in the IoT SiteWise User Guide. To identify an asset property, you must specify one of the following: The assetId and propertyId of an asset property. A propertyAlias, which is a data stream alias (for example, /company/windfarm/3/turbine/7/temperature). To define an asset property's alias, see UpdateAssetProperty.
    /// </remarks>
    public Task<GetAssetPropertyValueHistoryResponse> GetAssetPropertyValueHistory(GetAssetPropertyValueHistoryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/properties/history"),
            [],
            [
                new Param("assetId", request.AssetId),
                new Param("propertyId", request.PropertyId),
                new Param("propertyAlias", request.PropertyAlias),
                new Param("startDate", request.StartDate?.ToIso8601()),
                new Param("endDate", request.EndDate?.ToIso8601()),
                new Param("qualities", request.Qualities),
                new Param("timeOrdering", request.TimeOrdering),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetAssetPropertyValueHistoryResponse>(),
            GetAssetPropertyValueHistoryError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Asset Property Value History
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetAssetPropertyValueHistoryResponse"/> of <see cref="GetAssetPropertyValueHistoryError"/> instance.</returns>
    /// <remarks>
    /// Gets the history of an asset property's values. For more information, see Querying historical values in the IoT SiteWise User Guide. To identify an asset property, you must specify one of the following: The assetId and propertyId of an asset property. A propertyAlias, which is a data stream alias (for example, /company/windfarm/3/turbine/7/temperature). To define an asset property's alias, see UpdateAssetProperty.
    /// </remarks>
    public Task<ApiResult<GetAssetPropertyValueHistoryResponse, GetAssetPropertyValueHistoryError>> GetAssetPropertyValueHistoryAsResult(GetAssetPropertyValueHistoryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/properties/history"),
            [],
            [
                new Param("assetId", request.AssetId),
                new Param("propertyId", request.PropertyId),
                new Param("propertyAlias", request.PropertyAlias),
                new Param("startDate", request.StartDate?.ToIso8601()),
                new Param("endDate", request.EndDate?.ToIso8601()),
                new Param("qualities", request.Qualities),
                new Param("timeOrdering", request.TimeOrdering),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetAssetPropertyValueHistoryResponse>(),
            GetAssetPropertyValueHistoryError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Interpolated Asset Property Values
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetInterpolatedAssetPropertyValuesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetInterpolatedAssetPropertyValuesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get interpolated values for an asset property for a specified time interval, during a period of time. If your time series is missing data points during the specified time interval, you can use interpolation to estimate the missing data. For example, you can use this operation to return the interpolated temperature values for a wind turbine every 24 hours over a duration of 7 days. To identify an asset property, you must specify one of the following: The assetId and propertyId of an asset property. A propertyAlias, which is a data stream alias (for example, /company/windfarm/3/turbine/7/temperature). To define an asset property's alias, see UpdateAssetProperty.
    /// </remarks>
    public Task<GetInterpolatedAssetPropertyValuesResponse> GetInterpolatedAssetPropertyValues(GetInterpolatedAssetPropertyValuesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/properties/interpolated"),
            [],
            [
                new Param("startTimeInSeconds", request.StartTimeInSeconds),
                new Param("endTimeInSeconds", request.EndTimeInSeconds),
                new Param("quality", request.Quality),
                new Param("intervalInSeconds", request.IntervalInSeconds),
                new Param("type", request.Type),
                new Param("assetId", request.AssetId),
                new Param("propertyId", request.PropertyId),
                new Param("propertyAlias", request.PropertyAlias),
                new Param("startTimeOffsetInNanos", request.StartTimeOffsetInNanos),
                new Param("endTimeOffsetInNanos", request.EndTimeOffsetInNanos),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
                new Param("intervalWindowInSeconds", request.IntervalWindowInSeconds),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetInterpolatedAssetPropertyValuesResponse>(),
            GetInterpolatedAssetPropertyValuesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Interpolated Asset Property Values
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetInterpolatedAssetPropertyValuesResponse"/> of <see cref="GetInterpolatedAssetPropertyValuesError"/> instance.</returns>
    /// <remarks>
    /// Get interpolated values for an asset property for a specified time interval, during a period of time. If your time series is missing data points during the specified time interval, you can use interpolation to estimate the missing data. For example, you can use this operation to return the interpolated temperature values for a wind turbine every 24 hours over a duration of 7 days. To identify an asset property, you must specify one of the following: The assetId and propertyId of an asset property. A propertyAlias, which is a data stream alias (for example, /company/windfarm/3/turbine/7/temperature). To define an asset property's alias, see UpdateAssetProperty.
    /// </remarks>
    public Task<ApiResult<GetInterpolatedAssetPropertyValuesResponse, GetInterpolatedAssetPropertyValuesError>> GetInterpolatedAssetPropertyValuesAsResult(GetInterpolatedAssetPropertyValuesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/properties/interpolated"),
            [],
            [
                new Param("startTimeInSeconds", request.StartTimeInSeconds),
                new Param("endTimeInSeconds", request.EndTimeInSeconds),
                new Param("quality", request.Quality),
                new Param("intervalInSeconds", request.IntervalInSeconds),
                new Param("type", request.Type),
                new Param("assetId", request.AssetId),
                new Param("propertyId", request.PropertyId),
                new Param("propertyAlias", request.PropertyAlias),
                new Param("startTimeOffsetInNanos", request.StartTimeOffsetInNanos),
                new Param("endTimeOffsetInNanos", request.EndTimeOffsetInNanos),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
                new Param("intervalWindowInSeconds", request.IntervalWindowInSeconds),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetInterpolatedAssetPropertyValuesResponse>(),
            GetInterpolatedAssetPropertyValuesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Asset Model Properties
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListAssetModelPropertiesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListAssetModelProperties2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a paginated list of properties associated with an asset model. If you update properties associated with the model before you finish listing all the properties, you need to start all over again.
    /// </remarks>
    public Task<ListAssetModelPropertiesResponse> ListAssetModelProperties2(ListAssetModelProperties2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/asset-models/{assetModelId}/properties"),
            [new TemplateParam("assetModelId", request.AssetModelId)],
            [
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
                new Param("filter", request.Filter),
                new Param("assetModelVersion", request.AssetModelVersion),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListAssetModelPropertiesResponse>(),
            ListAssetModelProperties2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Asset Model Properties
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListAssetModelPropertiesResponse"/> of <see cref="ListAssetModelProperties2Error"/> instance.</returns>
    /// <remarks>
    /// Retrieves a paginated list of properties associated with an asset model. If you update properties associated with the model before you finish listing all the properties, you need to start all over again.
    /// </remarks>
    public Task<ApiResult<ListAssetModelPropertiesResponse, ListAssetModelProperties2Error>> ListAssetModelProperties2AsResult(ListAssetModelProperties2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/asset-models/{assetModelId}/properties"),
            [new TemplateParam("assetModelId", request.AssetModelId)],
            [
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
                new Param("filter", request.Filter),
                new Param("assetModelVersion", request.AssetModelVersion),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListAssetModelPropertiesResponse>(),
            ListAssetModelProperties2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Asset Properties
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListAssetPropertiesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListAssetProperties2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a paginated list of properties associated with an asset. If you update properties associated with the model before you finish listing all the properties, you need to start all over again.
    /// </remarks>
    public Task<ListAssetPropertiesResponse> ListAssetProperties2(ListAssetProperties2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/assets/{assetId}/properties"),
            [new TemplateParam("assetId", request.AssetId)],
            [
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
                new Param("filter", request.Filter),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListAssetPropertiesResponse>(),
            ListAssetProperties2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Asset Properties
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListAssetPropertiesResponse"/> of <see cref="ListAssetProperties2Error"/> instance.</returns>
    /// <remarks>
    /// Retrieves a paginated list of properties associated with an asset. If you update properties associated with the model before you finish listing all the properties, you need to start all over again.
    /// </remarks>
    public Task<ApiResult<ListAssetPropertiesResponse, ListAssetProperties2Error>> ListAssetProperties2AsResult(ListAssetProperties2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/assets/{assetId}/properties"),
            [new TemplateParam("assetId", request.AssetId)],
            [
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
                new Param("filter", request.Filter),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListAssetPropertiesResponse>(),
            ListAssetProperties2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Asset Property
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateAssetProperty2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates an asset property's alias and notification state. This operation overwrites the property's existing alias and notification state. To keep your existing property's alias or notification state, you must include the existing values in the UpdateAssetProperty request. For more information, see DescribeAssetProperty.
    /// </remarks>
    public Task<string> UpdateAssetProperty2(UpdateAssetProperty2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/assets/{assetId}/properties/{propertyId}"),
            [new TemplateParam("assetId", request.AssetId), new TemplateParam("propertyId", request.PropertyId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            UpdateAssetProperty2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Asset Property
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="UpdateAssetProperty2Error"/> instance.</returns>
    /// <remarks>
    /// Updates an asset property's alias and notification state. This operation overwrites the property's existing alias and notification state. To keep your existing property's alias or notification state, you must include the existing values in the UpdateAssetProperty request. For more information, see DescribeAssetProperty.
    /// </remarks>
    public Task<ApiResult<string, UpdateAssetProperty2Error>> UpdateAssetProperty2AsResult(UpdateAssetProperty2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/assets/{assetId}/properties/{propertyId}"),
            [new TemplateParam("assetId", request.AssetId), new TemplateParam("propertyId", request.PropertyId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            UpdateAssetProperty2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
