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
using AmazonIotSitewise.Requests.AssetModels;

namespace AmazonIotSitewise.Api;

public sealed class AssetModels
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal AssetModels(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Asset Model
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateAssetModelResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateAssetModelError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates an asset model from specified property and hierarchy definitions. You create assets from asset models. With asset models, you can easily create assets of the same type that have standardized definitions. Each asset created from a model inherits the asset model's property and hierarchy definitions. For more information, see Defining asset models in the IoT SiteWise User Guide. You can create three types of asset models, ASSET_MODEL, COMPONENT_MODEL, or an INTERFACE. ASSET_MODEL – (default) An asset model that you can use to create assets. Can't be included as a component in another asset model. COMPONENT_MODEL – A reusable component that you can include in the composite models of other asset models. You can't create assets directly from this type of asset model. INTERFACE – An interface is a type of model that defines a standard structure that can be applied to different asset models.
    /// </remarks>
    public Task<CreateAssetModelResponse> CreateAssetModel(CreateAssetModelRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/asset-models"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateAssetModelResponse>(),
            CreateAssetModelError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Asset Model
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateAssetModelResponse"/> of <see cref="CreateAssetModelError"/> instance.</returns>
    /// <remarks>
    /// Creates an asset model from specified property and hierarchy definitions. You create assets from asset models. With asset models, you can easily create assets of the same type that have standardized definitions. Each asset created from a model inherits the asset model's property and hierarchy definitions. For more information, see Defining asset models in the IoT SiteWise User Guide. You can create three types of asset models, ASSET_MODEL, COMPONENT_MODEL, or an INTERFACE. ASSET_MODEL – (default) An asset model that you can use to create assets. Can't be included as a component in another asset model. COMPONENT_MODEL – A reusable component that you can include in the composite models of other asset models. You can't create assets directly from this type of asset model. INTERFACE – An interface is a type of model that defines a standard structure that can be applied to different asset models.
    /// </remarks>
    public Task<ApiResult<CreateAssetModelResponse, CreateAssetModelError>> CreateAssetModelAsResult(CreateAssetModelRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/asset-models"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateAssetModelResponse>(),
            CreateAssetModelError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Asset Model
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteAssetModelResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteAssetModelError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes an asset model. This action can't be undone. You must delete all assets created from an asset model before you can delete the model. Also, you can't delete an asset model if a parent asset model exists that contains a property formula expression that depends on the asset model that you want to delete. For more information, see Deleting assets and models in the IoT SiteWise User Guide.
    /// </remarks>
    public Task<DeleteAssetModelResponse> DeleteAssetModel(DeleteAssetModelRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/asset-models/{assetModelId}"),
            [new TemplateParam("assetModelId", request.AssetModelId)],
            [new Param("clientToken", request.ClientToken)],
            [
                new HeaderParam("If-Match", request.IfMatch),
                new HeaderParam("If-None-Match", request.IfNoneMatch),
                new HeaderParam("Match-For-Version-Type", request.MatchForVersionType),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteAssetModelResponse>(),
            DeleteAssetModelError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Asset Model
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeleteAssetModelResponse"/> of <see cref="DeleteAssetModelError"/> instance.</returns>
    /// <remarks>
    /// Deletes an asset model. This action can't be undone. You must delete all assets created from an asset model before you can delete the model. Also, you can't delete an asset model if a parent asset model exists that contains a property formula expression that depends on the asset model that you want to delete. For more information, see Deleting assets and models in the IoT SiteWise User Guide.
    /// </remarks>
    public Task<ApiResult<DeleteAssetModelResponse, DeleteAssetModelError>> DeleteAssetModelAsResult(DeleteAssetModelRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/asset-models/{assetModelId}"),
            [new TemplateParam("assetModelId", request.AssetModelId)],
            [new Param("clientToken", request.ClientToken)],
            [
                new HeaderParam("If-Match", request.IfMatch),
                new HeaderParam("If-None-Match", request.IfNoneMatch),
                new HeaderParam("Match-For-Version-Type", request.MatchForVersionType),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteAssetModelResponse>(),
            DeleteAssetModelError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Asset Model
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeAssetModelResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeAssetModelError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves information about an asset model. This includes details about the asset model's properties, hierarchies, composite models, and any interface relationships if the asset model implements interfaces.
    /// </remarks>
    public Task<DescribeAssetModelResponse> DescribeAssetModel(DescribeAssetModelRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/asset-models/{assetModelId}"),
            [new TemplateParam("assetModelId", request.AssetModelId)],
            [
                new Param("excludeProperties", request.ExcludeProperties),
                new Param("assetModelVersion", request.AssetModelVersion),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeAssetModelResponse>(),
            DescribeAssetModelError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Asset Model
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeAssetModelResponse"/> of <see cref="DescribeAssetModelError"/> instance.</returns>
    /// <remarks>
    /// Retrieves information about an asset model. This includes details about the asset model's properties, hierarchies, composite models, and any interface relationships if the asset model implements interfaces.
    /// </remarks>
    public Task<ApiResult<DescribeAssetModelResponse, DescribeAssetModelError>> DescribeAssetModelAsResult(DescribeAssetModelRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/asset-models/{assetModelId}"),
            [new TemplateParam("assetModelId", request.AssetModelId)],
            [
                new Param("excludeProperties", request.ExcludeProperties),
                new Param("assetModelVersion", request.AssetModelVersion),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeAssetModelResponse>(),
            DescribeAssetModelError.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="ListAssetModelPropertiesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a paginated list of properties associated with an asset model. If you update properties associated with the model before you finish listing all the properties, you need to start all over again.
    /// </remarks>
    public Task<ListAssetModelPropertiesResponse> ListAssetModelProperties(ListAssetModelPropertiesRequest request,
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
            ListAssetModelPropertiesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Asset Model Properties
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListAssetModelPropertiesResponse"/> of <see cref="ListAssetModelPropertiesError"/> instance.</returns>
    /// <remarks>
    /// Retrieves a paginated list of properties associated with an asset model. If you update properties associated with the model before you finish listing all the properties, you need to start all over again.
    /// </remarks>
    public Task<ApiResult<ListAssetModelPropertiesResponse, ListAssetModelPropertiesError>> ListAssetModelPropertiesAsResult(ListAssetModelPropertiesRequest request,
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
            ListAssetModelPropertiesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Asset Models
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListAssetModelsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListAssetModelsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a paginated list of summaries of all asset models.
    /// </remarks>
    public Task<ListAssetModelsResponse> ListAssetModels(ListAssetModelsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/asset-models"),
            [],
            [
                new Param("assetModelTypes", request.AssetModelTypes),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
                new Param("assetModelVersion", request.AssetModelVersion),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListAssetModelsResponse>(),
            ListAssetModelsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Asset Models
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListAssetModelsResponse"/> of <see cref="ListAssetModelsError"/> instance.</returns>
    /// <remarks>
    /// Retrieves a paginated list of summaries of all asset models.
    /// </remarks>
    public Task<ApiResult<ListAssetModelsResponse, ListAssetModelsError>> ListAssetModelsAsResult(ListAssetModelsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/asset-models"),
            [],
            [
                new Param("assetModelTypes", request.AssetModelTypes),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
                new Param("assetModelVersion", request.AssetModelVersion),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListAssetModelsResponse>(),
            ListAssetModelsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Interface Relationships
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListInterfaceRelationshipsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListInterfaceRelationshipsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a paginated list of asset models that have a specific interface asset model applied to them.
    /// </remarks>
    public Task<ListInterfaceRelationshipsResponse> ListInterfaceRelationships(ListInterfaceRelationshipsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/interface/{interfaceAssetModelId}/asset-models"),
            [new TemplateParam("interfaceAssetModelId", request.InterfaceAssetModelId)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListInterfaceRelationshipsResponse>(),
            ListInterfaceRelationshipsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Interface Relationships
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListInterfaceRelationshipsResponse"/> of <see cref="ListInterfaceRelationshipsError"/> instance.</returns>
    /// <remarks>
    /// Retrieves a paginated list of asset models that have a specific interface asset model applied to them.
    /// </remarks>
    public Task<ApiResult<ListInterfaceRelationshipsResponse, ListInterfaceRelationshipsError>> ListInterfaceRelationshipsAsResult(ListInterfaceRelationshipsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/interface/{interfaceAssetModelId}/asset-models"),
            [new TemplateParam("interfaceAssetModelId", request.InterfaceAssetModelId)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListInterfaceRelationshipsResponse>(),
            ListInterfaceRelationshipsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Asset Model
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateAssetModelResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateAssetModelError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates an asset model and all of the assets that were created from the model. Each asset created from the model inherits the updated asset model's property and hierarchy definitions. For more information, see Updating assets and models in the IoT SiteWise User Guide. If you remove a property from an asset model, IoT SiteWise deletes all previous data for that property. You can’t change the type or data type of an existing property. To replace an existing asset model property with a new one with the same name, do the following: Submit an UpdateAssetModel request with the entire existing property removed. Submit a second UpdateAssetModel request that includes the new property. The new asset property will have the same name as the previous one and IoT SiteWise will generate a new unique id.
    /// </remarks>
    public Task<UpdateAssetModelResponse> UpdateAssetModel(UpdateAssetModelRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/asset-models/{assetModelId}"),
            [new TemplateParam("assetModelId", request.AssetModelId)],
            [],
            [
                new HeaderParam("If-Match", request.IfMatch),
                new HeaderParam("If-None-Match", request.IfNoneMatch),
                new HeaderParam("Match-For-Version-Type", request.MatchForVersionType),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateAssetModelResponse>(),
            UpdateAssetModelError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Asset Model
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateAssetModelResponse"/> of <see cref="UpdateAssetModelError"/> instance.</returns>
    /// <remarks>
    /// Updates an asset model and all of the assets that were created from the model. Each asset created from the model inherits the updated asset model's property and hierarchy definitions. For more information, see Updating assets and models in the IoT SiteWise User Guide. If you remove a property from an asset model, IoT SiteWise deletes all previous data for that property. You can’t change the type or data type of an existing property. To replace an existing asset model property with a new one with the same name, do the following: Submit an UpdateAssetModel request with the entire existing property removed. Submit a second UpdateAssetModel request that includes the new property. The new asset property will have the same name as the previous one and IoT SiteWise will generate a new unique id.
    /// </remarks>
    public Task<ApiResult<UpdateAssetModelResponse, UpdateAssetModelError>> UpdateAssetModelAsResult(UpdateAssetModelRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/asset-models/{assetModelId}"),
            [new TemplateParam("assetModelId", request.AssetModelId)],
            [],
            [
                new HeaderParam("If-Match", request.IfMatch),
                new HeaderParam("If-None-Match", request.IfNoneMatch),
                new HeaderParam("Match-For-Version-Type", request.MatchForVersionType),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateAssetModelResponse>(),
            UpdateAssetModelError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
