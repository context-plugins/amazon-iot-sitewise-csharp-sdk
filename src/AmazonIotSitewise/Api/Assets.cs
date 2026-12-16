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
using AmazonIotSitewise.Requests.Assets;

namespace AmazonIotSitewise.Api;

public sealed class Assets
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Assets(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Associate Assets
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AssociateAssetsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Associates a child asset with the given parent asset through a hierarchy defined in the parent asset's model. For more information, see Associating assets in the IoT SiteWise User Guide.
    /// </remarks>
    public Task<string> AssociateAssets(AssociateAssetsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/assets/{assetId}/associate"),
            [new TemplateParam("assetId", request.AssetId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            AssociateAssetsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Associate Assets
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="AssociateAssetsError"/> instance.</returns>
    /// <remarks>
    /// Associates a child asset with the given parent asset through a hierarchy defined in the parent asset's model. For more information, see Associating assets in the IoT SiteWise User Guide.
    /// </remarks>
    public Task<ApiResult<string, AssociateAssetsError>> AssociateAssetsAsResult(AssociateAssetsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/assets/{assetId}/associate"),
            [new TemplateParam("assetId", request.AssetId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            AssociateAssetsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Associate Project Assets
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BatchAssociateProjectAssetsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="BatchAssociateProjectAssetsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// The IoT SiteWise Monitor feature will no longer be open to new customers starting November 7, 2025. If you would like to use the IoT SiteWise Monitor feature, sign up prior to that date. Existing customers can continue to use the service as normal. For more information, see IoT SiteWise Monitor availability change. Associates a group (batch) of assets with an IoT SiteWise Monitor project.
    /// </remarks>
    public Task<BatchAssociateProjectAssetsResponse> BatchAssociateProjectAssets(BatchAssociateProjectAssetsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/projects/{projectId}/assets/associate"),
            [new TemplateParam("projectId", request.ProjectId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchAssociateProjectAssetsResponse>(),
            BatchAssociateProjectAssetsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Associate Project Assets
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BatchAssociateProjectAssetsResponse"/> of <see cref="BatchAssociateProjectAssetsError"/> instance.</returns>
    /// <remarks>
    /// The IoT SiteWise Monitor feature will no longer be open to new customers starting November 7, 2025. If you would like to use the IoT SiteWise Monitor feature, sign up prior to that date. Existing customers can continue to use the service as normal. For more information, see IoT SiteWise Monitor availability change. Associates a group (batch) of assets with an IoT SiteWise Monitor project.
    /// </remarks>
    public Task<ApiResult<BatchAssociateProjectAssetsResponse, BatchAssociateProjectAssetsError>> BatchAssociateProjectAssetsAsResult(BatchAssociateProjectAssetsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/projects/{projectId}/assets/associate"),
            [new TemplateParam("projectId", request.ProjectId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchAssociateProjectAssetsResponse>(),
            BatchAssociateProjectAssetsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Disassociate Project Assets
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BatchDisassociateProjectAssetsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="BatchDisassociateProjectAssetsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Disassociates a group (batch) of assets from an IoT SiteWise Monitor project.
    /// </remarks>
    public Task<BatchDisassociateProjectAssetsResponse> BatchDisassociateProjectAssets(BatchDisassociateProjectAssetsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/projects/{projectId}/assets/disassociate"),
            [new TemplateParam("projectId", request.ProjectId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchDisassociateProjectAssetsResponse>(),
            BatchDisassociateProjectAssetsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Disassociate Project Assets
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BatchDisassociateProjectAssetsResponse"/> of <see cref="BatchDisassociateProjectAssetsError"/> instance.</returns>
    /// <remarks>
    /// Disassociates a group (batch) of assets from an IoT SiteWise Monitor project.
    /// </remarks>
    public Task<ApiResult<BatchDisassociateProjectAssetsResponse, BatchDisassociateProjectAssetsError>> BatchDisassociateProjectAssetsAsResult(BatchDisassociateProjectAssetsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/projects/{projectId}/assets/disassociate"),
            [new TemplateParam("projectId", request.ProjectId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchDisassociateProjectAssetsResponse>(),
            BatchDisassociateProjectAssetsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Asset
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateAssetResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateAssetError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates an asset from an existing asset model. For more information, see Creating assets in the IoT SiteWise User Guide.
    /// </remarks>
    public Task<CreateAssetResponse> CreateAsset(CreateAssetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/assets"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateAssetResponse>(),
            CreateAssetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Asset
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateAssetResponse"/> of <see cref="CreateAssetError"/> instance.</returns>
    /// <remarks>
    /// Creates an asset from an existing asset model. For more information, see Creating assets in the IoT SiteWise User Guide.
    /// </remarks>
    public Task<ApiResult<CreateAssetResponse, CreateAssetError>> CreateAssetAsResult(CreateAssetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/assets"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateAssetResponse>(),
            CreateAssetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Asset
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteAssetResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteAssetError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes an asset. This action can't be undone. For more information, see Deleting assets and models in the IoT SiteWise User Guide. You can't delete an asset that's associated to another asset. For more information, see DisassociateAssets.
    /// </remarks>
    public Task<DeleteAssetResponse> DeleteAsset(DeleteAssetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/assets/{assetId}"),
            [new TemplateParam("assetId", request.AssetId)],
            [new Param("clientToken", request.ClientToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteAssetResponse>(),
            DeleteAssetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Asset
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeleteAssetResponse"/> of <see cref="DeleteAssetError"/> instance.</returns>
    /// <remarks>
    /// Deletes an asset. This action can't be undone. For more information, see Deleting assets and models in the IoT SiteWise User Guide. You can't delete an asset that's associated to another asset. For more information, see DisassociateAssets.
    /// </remarks>
    public Task<ApiResult<DeleteAssetResponse, DeleteAssetError>> DeleteAssetAsResult(DeleteAssetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/assets/{assetId}"),
            [new TemplateParam("assetId", request.AssetId)],
            [new Param("clientToken", request.ClientToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteAssetResponse>(),
            DeleteAssetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Asset
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeAssetResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeAssetError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves information about an asset.
    /// </remarks>
    public Task<DescribeAssetResponse> DescribeAsset(DescribeAssetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/assets/{assetId}"),
            [new TemplateParam("assetId", request.AssetId)],
            [new Param("excludeProperties", request.ExcludeProperties)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeAssetResponse>(),
            DescribeAssetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Asset
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeAssetResponse"/> of <see cref="DescribeAssetError"/> instance.</returns>
    /// <remarks>
    /// Retrieves information about an asset.
    /// </remarks>
    public Task<ApiResult<DescribeAssetResponse, DescribeAssetError>> DescribeAssetAsResult(DescribeAssetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/assets/{assetId}"),
            [new TemplateParam("assetId", request.AssetId)],
            [new Param("excludeProperties", request.ExcludeProperties)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeAssetResponse>(),
            DescribeAssetError.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeAssetPropertyError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves information about an asset property. When you call this operation for an attribute property, this response includes the default attribute value that you define in the asset model. If you update the default value in the model, this operation's response includes the new default value. This operation doesn't return the value of the asset property. To get the value of an asset property, use GetAssetPropertyValue.
    /// </remarks>
    public Task<DescribeAssetPropertyResponse> DescribeAssetProperty(DescribeAssetPropertyRequest request,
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
            DescribeAssetPropertyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Asset Property
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeAssetPropertyResponse"/> of <see cref="DescribeAssetPropertyError"/> instance.</returns>
    /// <remarks>
    /// Retrieves information about an asset property. When you call this operation for an attribute property, this response includes the default attribute value that you define in the asset model. If you update the default value in the model, this operation's response includes the new default value. This operation doesn't return the value of the asset property. To get the value of an asset property, use GetAssetPropertyValue.
    /// </remarks>
    public Task<ApiResult<DescribeAssetPropertyResponse, DescribeAssetPropertyError>> DescribeAssetPropertyAsResult(DescribeAssetPropertyRequest request,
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
            DescribeAssetPropertyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disassociate Assets
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DisassociateAssetsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Disassociates a child asset from the given parent asset through a hierarchy defined in the parent asset's model.
    /// </remarks>
    public Task<string> DisassociateAssets(DisassociateAssetsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/assets/{assetId}/disassociate"),
            [new TemplateParam("assetId", request.AssetId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            DisassociateAssetsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disassociate Assets
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="DisassociateAssetsError"/> instance.</returns>
    /// <remarks>
    /// Disassociates a child asset from the given parent asset through a hierarchy defined in the parent asset's model.
    /// </remarks>
    public Task<ApiResult<string, DisassociateAssetsError>> DisassociateAssetsAsResult(DisassociateAssetsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/assets/{assetId}/disassociate"),
            [new TemplateParam("assetId", request.AssetId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            DisassociateAssetsError.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="ListAssetPropertiesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a paginated list of properties associated with an asset. If you update properties associated with the model before you finish listing all the properties, you need to start all over again.
    /// </remarks>
    public Task<ListAssetPropertiesResponse> ListAssetProperties(ListAssetPropertiesRequest request,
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
            ListAssetPropertiesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Asset Properties
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListAssetPropertiesResponse"/> of <see cref="ListAssetPropertiesError"/> instance.</returns>
    /// <remarks>
    /// Retrieves a paginated list of properties associated with an asset. If you update properties associated with the model before you finish listing all the properties, you need to start all over again.
    /// </remarks>
    public Task<ApiResult<ListAssetPropertiesResponse, ListAssetPropertiesError>> ListAssetPropertiesAsResult(ListAssetPropertiesRequest request,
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
            ListAssetPropertiesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Asset Relationships
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListAssetRelationshipsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListAssetRelationshipsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a paginated list of asset relationships for an asset. You can use this operation to identify an asset's root asset and all associated assets between that asset and its root.
    /// </remarks>
    public Task<ListAssetRelationshipsResponse> ListAssetRelationships(ListAssetRelationshipsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/assets/{assetId}/assetRelationships"),
            [new TemplateParam("assetId", request.AssetId)],
            [
                new Param("traversalType", request.TraversalType),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListAssetRelationshipsResponse>(),
            ListAssetRelationshipsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Asset Relationships
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListAssetRelationshipsResponse"/> of <see cref="ListAssetRelationshipsError"/> instance.</returns>
    /// <remarks>
    /// Retrieves a paginated list of asset relationships for an asset. You can use this operation to identify an asset's root asset and all associated assets between that asset and its root.
    /// </remarks>
    public Task<ApiResult<ListAssetRelationshipsResponse, ListAssetRelationshipsError>> ListAssetRelationshipsAsResult(ListAssetRelationshipsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/assets/{assetId}/assetRelationships"),
            [new TemplateParam("assetId", request.AssetId)],
            [
                new Param("traversalType", request.TraversalType),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListAssetRelationshipsResponse>(),
            ListAssetRelationshipsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Assets
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListAssetsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListAssetsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a paginated list of asset summaries. You can use this operation to do the following: List assets based on a specific asset model. List top-level assets. You can't use this operation to list all assets. To retrieve summaries for all of your assets, use ListAssetModels to get all of your asset model IDs. Then, use ListAssets to get all assets for each asset model.
    /// </remarks>
    public Task<ListAssetsResponse> ListAssets(ListAssetsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/assets"),
            [],
            [
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
                new Param("assetModelId", request.AssetModelId),
                new Param("filter", request.Filter),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListAssetsResponse>(),
            ListAssetsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Assets
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListAssetsResponse"/> of <see cref="ListAssetsError"/> instance.</returns>
    /// <remarks>
    /// Retrieves a paginated list of asset summaries. You can use this operation to do the following: List assets based on a specific asset model. List top-level assets. You can't use this operation to list all assets. To retrieve summaries for all of your assets, use ListAssetModels to get all of your asset model IDs. Then, use ListAssets to get all assets for each asset model.
    /// </remarks>
    public Task<ApiResult<ListAssetsResponse, ListAssetsError>> ListAssetsAsResult(ListAssetsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/assets"),
            [],
            [
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
                new Param("assetModelId", request.AssetModelId),
                new Param("filter", request.Filter),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListAssetsResponse>(),
            ListAssetsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Associated Assets
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListAssociatedAssetsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListAssociatedAssetsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a paginated list of associated assets. You can use this operation to do the following: CHILD - List all child assets associated to the asset. PARENT - List the asset's parent asset.
    /// </remarks>
    public Task<ListAssociatedAssetsResponse> ListAssociatedAssets(ListAssociatedAssetsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/assets/{assetId}/hierarchies"),
            [new TemplateParam("assetId", request.AssetId)],
            [
                new Param("hierarchyId", request.HierarchyId),
                new Param("traversalDirection", request.TraversalDirection),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListAssociatedAssetsResponse>(),
            ListAssociatedAssetsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Associated Assets
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListAssociatedAssetsResponse"/> of <see cref="ListAssociatedAssetsError"/> instance.</returns>
    /// <remarks>
    /// Retrieves a paginated list of associated assets. You can use this operation to do the following: CHILD - List all child assets associated to the asset. PARENT - List the asset's parent asset.
    /// </remarks>
    public Task<ApiResult<ListAssociatedAssetsResponse, ListAssociatedAssetsError>> ListAssociatedAssetsAsResult(ListAssociatedAssetsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/assets/{assetId}/hierarchies"),
            [new TemplateParam("assetId", request.AssetId)],
            [
                new Param("hierarchyId", request.HierarchyId),
                new Param("traversalDirection", request.TraversalDirection),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListAssociatedAssetsResponse>(),
            ListAssociatedAssetsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Project Assets
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListProjectAssetsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListProjectAssetsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a paginated list of assets associated with an IoT SiteWise Monitor project.
    /// </remarks>
    public Task<ListProjectAssetsResponse> ListProjectAssets(ListProjectAssetsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/projects/{projectId}/assets"),
            [new TemplateParam("projectId", request.ProjectId)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListProjectAssetsResponse>(),
            ListProjectAssetsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Project Assets
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListProjectAssetsResponse"/> of <see cref="ListProjectAssetsError"/> instance.</returns>
    /// <remarks>
    /// Retrieves a paginated list of assets associated with an IoT SiteWise Monitor project.
    /// </remarks>
    public Task<ApiResult<ListProjectAssetsResponse, ListProjectAssetsError>> ListProjectAssetsAsResult(ListProjectAssetsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/projects/{projectId}/assets"),
            [new TemplateParam("projectId", request.ProjectId)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListProjectAssetsResponse>(),
            ListProjectAssetsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Asset
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateAssetResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateAssetError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates an asset's name. For more information, see Updating assets and models in the IoT SiteWise User Guide.
    /// </remarks>
    public Task<UpdateAssetResponse> UpdateAsset(UpdateAssetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/assets/{assetId}"),
            [new TemplateParam("assetId", request.AssetId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateAssetResponse>(),
            UpdateAssetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Asset
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateAssetResponse"/> of <see cref="UpdateAssetError"/> instance.</returns>
    /// <remarks>
    /// Updates an asset's name. For more information, see Updating assets and models in the IoT SiteWise User Guide.
    /// </remarks>
    public Task<ApiResult<UpdateAssetResponse, UpdateAssetError>> UpdateAssetAsResult(UpdateAssetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/assets/{assetId}"),
            [new TemplateParam("assetId", request.AssetId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateAssetResponse>(),
            UpdateAssetError.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateAssetPropertyError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates an asset property's alias and notification state. This operation overwrites the property's existing alias and notification state. To keep your existing property's alias or notification state, you must include the existing values in the UpdateAssetProperty request. For more information, see DescribeAssetProperty.
    /// </remarks>
    public Task<string> UpdateAssetProperty(UpdateAssetPropertyRequest request,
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
            UpdateAssetPropertyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Asset Property
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="UpdateAssetPropertyError"/> instance.</returns>
    /// <remarks>
    /// Updates an asset property's alias and notification state. This operation overwrites the property's existing alias and notification state. To keep your existing property's alias or notification state, you must include the existing values in the UpdateAssetProperty request. For more information, see DescribeAssetProperty.
    /// </remarks>
    public Task<ApiResult<string, UpdateAssetPropertyError>> UpdateAssetPropertyAsResult(UpdateAssetPropertyRequest request,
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
            UpdateAssetPropertyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
