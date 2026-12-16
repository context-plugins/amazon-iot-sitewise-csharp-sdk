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
using AmazonIotSitewise.Requests.CompositeModels;

namespace AmazonIotSitewise.Api;

public sealed class CompositeModels
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal CompositeModels(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Asset Model Composite Model
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateAssetModelCompositeModelResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateAssetModelCompositeModelError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a custom composite model from specified property and hierarchy definitions. There are two types of custom composite models, inline and component-model-based. Use component-model-based custom composite models to define standard, reusable components. A component-model-based custom composite model consists of a name, a description, and the ID of the component model it references. A component-model-based custom composite model has no properties of its own; its referenced component model provides its associated properties to any created assets. For more information, see Custom composite models (Components) in the IoT SiteWise User Guide. Use inline custom composite models to organize the properties of an asset model. The properties of inline custom composite models are local to the asset model where they are included and can't be used to create multiple assets. To create a component-model-based model, specify the composedAssetModelId of an existing asset model with assetModelType of COMPONENT_MODEL. To create an inline model, specify the assetModelCompositeModelProperties and don't include an composedAssetModelId.
    /// </remarks>
    public Task<CreateAssetModelCompositeModelResponse> CreateAssetModelCompositeModel(CreateAssetModelCompositeModelRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/asset-models/{assetModelId}/composite-models"),
            [new TemplateParam("assetModelId", request.AssetModelId)],
            [],
            [
                new HeaderParam("If-Match", request.IfMatch),
                new HeaderParam("If-None-Match", request.IfNoneMatch),
                new HeaderParam("Match-For-Version-Type", request.MatchForVersionType),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateAssetModelCompositeModelResponse>(),
            CreateAssetModelCompositeModelError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Asset Model Composite Model
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateAssetModelCompositeModelResponse"/> of <see cref="CreateAssetModelCompositeModelError"/> instance.</returns>
    /// <remarks>
    /// Creates a custom composite model from specified property and hierarchy definitions. There are two types of custom composite models, inline and component-model-based. Use component-model-based custom composite models to define standard, reusable components. A component-model-based custom composite model consists of a name, a description, and the ID of the component model it references. A component-model-based custom composite model has no properties of its own; its referenced component model provides its associated properties to any created assets. For more information, see Custom composite models (Components) in the IoT SiteWise User Guide. Use inline custom composite models to organize the properties of an asset model. The properties of inline custom composite models are local to the asset model where they are included and can't be used to create multiple assets. To create a component-model-based model, specify the composedAssetModelId of an existing asset model with assetModelType of COMPONENT_MODEL. To create an inline model, specify the assetModelCompositeModelProperties and don't include an composedAssetModelId.
    /// </remarks>
    public Task<ApiResult<CreateAssetModelCompositeModelResponse, CreateAssetModelCompositeModelError>> CreateAssetModelCompositeModelAsResult(CreateAssetModelCompositeModelRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/asset-models/{assetModelId}/composite-models"),
            [new TemplateParam("assetModelId", request.AssetModelId)],
            [],
            [
                new HeaderParam("If-Match", request.IfMatch),
                new HeaderParam("If-None-Match", request.IfNoneMatch),
                new HeaderParam("Match-For-Version-Type", request.MatchForVersionType),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateAssetModelCompositeModelResponse>(),
            CreateAssetModelCompositeModelError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Asset Model Composite Model
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteAssetModelCompositeModelResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteAssetModelCompositeModelError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a composite model. This action can't be undone. You must delete all assets created from a composite model before you can delete the model. Also, you can't delete a composite model if a parent asset model exists that contains a property formula expression that depends on the asset model that you want to delete. For more information, see Deleting assets and models in the IoT SiteWise User Guide.
    /// </remarks>
    public Task<DeleteAssetModelCompositeModelResponse> DeleteAssetModelCompositeModel(DeleteAssetModelCompositeModelRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/asset-models/{assetModelId}/composite-models/{assetModelCompositeModelId}"),
            [
                new TemplateParam("assetModelId", request.AssetModelId),
                new TemplateParam("assetModelCompositeModelId", request.AssetModelCompositeModelId),
            ],
            [new Param("clientToken", request.ClientToken)],
            [
                new HeaderParam("If-Match", request.IfMatch),
                new HeaderParam("If-None-Match", request.IfNoneMatch),
                new HeaderParam("Match-For-Version-Type", request.MatchForVersionType),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteAssetModelCompositeModelResponse>(),
            DeleteAssetModelCompositeModelError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Asset Model Composite Model
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeleteAssetModelCompositeModelResponse"/> of <see cref="DeleteAssetModelCompositeModelError"/> instance.</returns>
    /// <remarks>
    /// Deletes a composite model. This action can't be undone. You must delete all assets created from a composite model before you can delete the model. Also, you can't delete a composite model if a parent asset model exists that contains a property formula expression that depends on the asset model that you want to delete. For more information, see Deleting assets and models in the IoT SiteWise User Guide.
    /// </remarks>
    public Task<ApiResult<DeleteAssetModelCompositeModelResponse, DeleteAssetModelCompositeModelError>> DeleteAssetModelCompositeModelAsResult(DeleteAssetModelCompositeModelRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/asset-models/{assetModelId}/composite-models/{assetModelCompositeModelId}"),
            [
                new TemplateParam("assetModelId", request.AssetModelId),
                new TemplateParam("assetModelCompositeModelId", request.AssetModelCompositeModelId),
            ],
            [new Param("clientToken", request.ClientToken)],
            [
                new HeaderParam("If-Match", request.IfMatch),
                new HeaderParam("If-None-Match", request.IfNoneMatch),
                new HeaderParam("Match-For-Version-Type", request.MatchForVersionType),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteAssetModelCompositeModelResponse>(),
            DeleteAssetModelCompositeModelError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Asset Composite Model
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeAssetCompositeModelResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeAssetCompositeModelError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves information about an asset composite model (also known as an asset component). An AssetCompositeModel is an instance of an AssetModelCompositeModel. If you want to see information about the model this is based on, call DescribeAssetModelCompositeModel.
    /// </remarks>
    public Task<DescribeAssetCompositeModelResponse> DescribeAssetCompositeModel(DescribeAssetCompositeModelRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/assets/{assetId}/composite-models/{assetCompositeModelId}"),
            [
                new TemplateParam("assetId", request.AssetId),
                new TemplateParam("assetCompositeModelId", request.AssetCompositeModelId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeAssetCompositeModelResponse>(),
            DescribeAssetCompositeModelError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Asset Composite Model
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeAssetCompositeModelResponse"/> of <see cref="DescribeAssetCompositeModelError"/> instance.</returns>
    /// <remarks>
    /// Retrieves information about an asset composite model (also known as an asset component). An AssetCompositeModel is an instance of an AssetModelCompositeModel. If you want to see information about the model this is based on, call DescribeAssetModelCompositeModel.
    /// </remarks>
    public Task<ApiResult<DescribeAssetCompositeModelResponse, DescribeAssetCompositeModelError>> DescribeAssetCompositeModelAsResult(DescribeAssetCompositeModelRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/assets/{assetId}/composite-models/{assetCompositeModelId}"),
            [
                new TemplateParam("assetId", request.AssetId),
                new TemplateParam("assetCompositeModelId", request.AssetCompositeModelId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeAssetCompositeModelResponse>(),
            DescribeAssetCompositeModelError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Asset Model Composite Model
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeAssetModelCompositeModelResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeAssetModelCompositeModelError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves information about an asset model composite model (also known as an asset model component). For more information, see Custom composite models (Components) in the IoT SiteWise User Guide.
    /// </remarks>
    public Task<DescribeAssetModelCompositeModelResponse> DescribeAssetModelCompositeModel(DescribeAssetModelCompositeModelRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/asset-models/{assetModelId}/composite-models/{assetModelCompositeModelId}"),
            [
                new TemplateParam("assetModelId", request.AssetModelId),
                new TemplateParam("assetModelCompositeModelId", request.AssetModelCompositeModelId),
            ],
            [new Param("assetModelVersion", request.AssetModelVersion)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeAssetModelCompositeModelResponse>(),
            DescribeAssetModelCompositeModelError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Asset Model Composite Model
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeAssetModelCompositeModelResponse"/> of <see cref="DescribeAssetModelCompositeModelError"/> instance.</returns>
    /// <remarks>
    /// Retrieves information about an asset model composite model (also known as an asset model component). For more information, see Custom composite models (Components) in the IoT SiteWise User Guide.
    /// </remarks>
    public Task<ApiResult<DescribeAssetModelCompositeModelResponse, DescribeAssetModelCompositeModelError>> DescribeAssetModelCompositeModelAsResult(DescribeAssetModelCompositeModelRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/asset-models/{assetModelId}/composite-models/{assetModelCompositeModelId}"),
            [
                new TemplateParam("assetModelId", request.AssetModelId),
                new TemplateParam("assetModelCompositeModelId", request.AssetModelCompositeModelId),
            ],
            [new Param("assetModelVersion", request.AssetModelVersion)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeAssetModelCompositeModelResponse>(),
            DescribeAssetModelCompositeModelError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Asset Model Composite Models
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListAssetModelCompositeModelsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListAssetModelCompositeModelsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a paginated list of composite models associated with the asset model
    /// </remarks>
    public Task<ListAssetModelCompositeModelsResponse> ListAssetModelCompositeModels(ListAssetModelCompositeModelsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/asset-models/{assetModelId}/composite-models"),
            [new TemplateParam("assetModelId", request.AssetModelId)],
            [
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
                new Param("assetModelVersion", request.AssetModelVersion),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListAssetModelCompositeModelsResponse>(),
            ListAssetModelCompositeModelsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Asset Model Composite Models
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListAssetModelCompositeModelsResponse"/> of <see cref="ListAssetModelCompositeModelsError"/> instance.</returns>
    /// <remarks>
    /// Retrieves a paginated list of composite models associated with the asset model
    /// </remarks>
    public Task<ApiResult<ListAssetModelCompositeModelsResponse, ListAssetModelCompositeModelsError>> ListAssetModelCompositeModelsAsResult(ListAssetModelCompositeModelsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/asset-models/{assetModelId}/composite-models"),
            [new TemplateParam("assetModelId", request.AssetModelId)],
            [
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
                new Param("assetModelVersion", request.AssetModelVersion),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListAssetModelCompositeModelsResponse>(),
            ListAssetModelCompositeModelsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Asset Model Composite Model
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateAssetModelCompositeModelResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateAssetModelCompositeModelError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates a composite model and all of the assets that were created from the model. Each asset created from the model inherits the updated asset model's property and hierarchy definitions. For more information, see Updating assets and models in the IoT SiteWise User Guide. If you remove a property from a composite asset model, IoT SiteWise deletes all previous data for that property. You can’t change the type or data type of an existing property. To replace an existing composite asset model property with a new one with the same name, do the following: Submit an UpdateAssetModelCompositeModel request with the entire existing property removed. Submit a second UpdateAssetModelCompositeModel request that includes the new property. The new asset property will have the same name as the previous one and IoT SiteWise will generate a new unique id.
    /// </remarks>
    public Task<UpdateAssetModelCompositeModelResponse> UpdateAssetModelCompositeModel(UpdateAssetModelCompositeModelRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/asset-models/{assetModelId}/composite-models/{assetModelCompositeModelId}"),
            [
                new TemplateParam("assetModelId", request.AssetModelId),
                new TemplateParam("assetModelCompositeModelId", request.AssetModelCompositeModelId),
            ],
            [],
            [
                new HeaderParam("If-Match", request.IfMatch),
                new HeaderParam("If-None-Match", request.IfNoneMatch),
                new HeaderParam("Match-For-Version-Type", request.MatchForVersionType),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateAssetModelCompositeModelResponse>(),
            UpdateAssetModelCompositeModelError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Asset Model Composite Model
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateAssetModelCompositeModelResponse"/> of <see cref="UpdateAssetModelCompositeModelError"/> instance.</returns>
    /// <remarks>
    /// Updates a composite model and all of the assets that were created from the model. Each asset created from the model inherits the updated asset model's property and hierarchy definitions. For more information, see Updating assets and models in the IoT SiteWise User Guide. If you remove a property from a composite asset model, IoT SiteWise deletes all previous data for that property. You can’t change the type or data type of an existing property. To replace an existing composite asset model property with a new one with the same name, do the following: Submit an UpdateAssetModelCompositeModel request with the entire existing property removed. Submit a second UpdateAssetModelCompositeModel request that includes the new property. The new asset property will have the same name as the previous one and IoT SiteWise will generate a new unique id.
    /// </remarks>
    public Task<ApiResult<UpdateAssetModelCompositeModelResponse, UpdateAssetModelCompositeModelError>> UpdateAssetModelCompositeModelAsResult(UpdateAssetModelCompositeModelRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/asset-models/{assetModelId}/composite-models/{assetModelCompositeModelId}"),
            [
                new TemplateParam("assetModelId", request.AssetModelId),
                new TemplateParam("assetModelCompositeModelId", request.AssetModelCompositeModelId),
            ],
            [],
            [
                new HeaderParam("If-Match", request.IfMatch),
                new HeaderParam("If-None-Match", request.IfNoneMatch),
                new HeaderParam("Match-For-Version-Type", request.MatchForVersionType),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateAssetModelCompositeModelResponse>(),
            UpdateAssetModelCompositeModelError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
