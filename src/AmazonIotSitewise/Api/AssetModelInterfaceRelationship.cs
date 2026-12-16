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
using AmazonIotSitewise.Requests.AssetModelInterfaceRelationship;

namespace AmazonIotSitewise.Api;

public sealed class AssetModelInterfaceRelationship
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal AssetModelInterfaceRelationship(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Delete Asset Model Interface Relationship
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteAssetModelInterfaceRelationshipResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteAssetModelInterfaceRelationshipError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes an interface relationship between an asset model and an interface asset model.
    /// </remarks>
    public Task<DeleteAssetModelInterfaceRelationshipResponse> DeleteAssetModelInterfaceRelationship(DeleteAssetModelInterfaceRelationshipRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/asset-models/{assetModelId}/interface/{interfaceAssetModelId}/asset-model-interface-relationship"),
            [
                new TemplateParam("assetModelId", request.AssetModelId),
                new TemplateParam("interfaceAssetModelId", request.InterfaceAssetModelId),
            ],
            [new Param("clientToken", request.ClientToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteAssetModelInterfaceRelationshipResponse>(),
            DeleteAssetModelInterfaceRelationshipError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Asset Model Interface Relationship
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeleteAssetModelInterfaceRelationshipResponse"/> of <see cref="DeleteAssetModelInterfaceRelationshipError"/> instance.</returns>
    /// <remarks>
    /// Deletes an interface relationship between an asset model and an interface asset model.
    /// </remarks>
    public Task<ApiResult<DeleteAssetModelInterfaceRelationshipResponse, DeleteAssetModelInterfaceRelationshipError>> DeleteAssetModelInterfaceRelationshipAsResult(DeleteAssetModelInterfaceRelationshipRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default(
                "/asset-models/{assetModelId}/interface/{interfaceAssetModelId}/asset-model-interface-relationship"),
            [
                new TemplateParam("assetModelId", request.AssetModelId),
                new TemplateParam("interfaceAssetModelId", request.InterfaceAssetModelId),
            ],
            [new Param("clientToken", request.ClientToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteAssetModelInterfaceRelationshipResponse>(),
            DeleteAssetModelInterfaceRelationshipError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Asset Model Interface Relationship
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeAssetModelInterfaceRelationshipResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeAssetModelInterfaceRelationshipError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves information about an interface relationship between an asset model and an interface asset model.
    /// </remarks>
    public Task<DescribeAssetModelInterfaceRelationshipResponse> DescribeAssetModelInterfaceRelationship(DescribeAssetModelInterfaceRelationshipRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/asset-models/{assetModelId}/interface/{interfaceAssetModelId}/asset-model-interface-relationship"),
            [
                new TemplateParam("assetModelId", request.AssetModelId),
                new TemplateParam("interfaceAssetModelId", request.InterfaceAssetModelId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeAssetModelInterfaceRelationshipResponse>(),
            DescribeAssetModelInterfaceRelationshipError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Asset Model Interface Relationship
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeAssetModelInterfaceRelationshipResponse"/> of <see cref="DescribeAssetModelInterfaceRelationshipError"/> instance.</returns>
    /// <remarks>
    /// Retrieves information about an interface relationship between an asset model and an interface asset model.
    /// </remarks>
    public Task<ApiResult<DescribeAssetModelInterfaceRelationshipResponse, DescribeAssetModelInterfaceRelationshipError>> DescribeAssetModelInterfaceRelationshipAsResult(DescribeAssetModelInterfaceRelationshipRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default(
                "/asset-models/{assetModelId}/interface/{interfaceAssetModelId}/asset-model-interface-relationship"),
            [
                new TemplateParam("assetModelId", request.AssetModelId),
                new TemplateParam("interfaceAssetModelId", request.InterfaceAssetModelId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeAssetModelInterfaceRelationshipResponse>(),
            DescribeAssetModelInterfaceRelationshipError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Put Asset Model Interface Relationship
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PutAssetModelInterfaceRelationshipResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PutAssetModelInterfaceRelationshipError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates or updates an interface relationship between an asset model and an interface asset model. This operation applies an interface to an asset model.
    /// </remarks>
    public Task<PutAssetModelInterfaceRelationshipResponse> PutAssetModelInterfaceRelationship(PutAssetModelInterfaceRelationshipRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/asset-models/{assetModelId}/interface/{interfaceAssetModelId}/asset-model-interface-relationship"),
            [
                new TemplateParam("assetModelId", request.AssetModelId),
                new TemplateParam("interfaceAssetModelId", request.InterfaceAssetModelId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<PutAssetModelInterfaceRelationshipResponse>(),
            PutAssetModelInterfaceRelationshipError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Put Asset Model Interface Relationship
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="PutAssetModelInterfaceRelationshipResponse"/> of <see cref="PutAssetModelInterfaceRelationshipError"/> instance.</returns>
    /// <remarks>
    /// Creates or updates an interface relationship between an asset model and an interface asset model. This operation applies an interface to an asset model.
    /// </remarks>
    public Task<ApiResult<PutAssetModelInterfaceRelationshipResponse, PutAssetModelInterfaceRelationshipError>> PutAssetModelInterfaceRelationshipAsResult(PutAssetModelInterfaceRelationshipRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default(
                "/asset-models/{assetModelId}/interface/{interfaceAssetModelId}/asset-model-interface-relationship"),
            [
                new TemplateParam("assetModelId", request.AssetModelId),
                new TemplateParam("interfaceAssetModelId", request.InterfaceAssetModelId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<PutAssetModelInterfaceRelationshipResponse>(),
            PutAssetModelInterfaceRelationshipError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
