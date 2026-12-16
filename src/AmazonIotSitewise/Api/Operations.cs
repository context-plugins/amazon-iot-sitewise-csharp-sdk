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
using AmazonIotSitewise.Requests.Operations;

namespace AmazonIotSitewise.Api;

public sealed class Operations
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Operations(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Describe Computation Model Execution Summary
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeComputationModelExecutionSummaryResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeComputationModelExecutionSummaryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves information about the execution summary of a computation model.
    /// </remarks>
    public Task<DescribeComputationModelExecutionSummaryResponse> DescribeComputationModelExecutionSummary(DescribeComputationModelExecutionSummaryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/computation-models/{computationModelId}/execution-summary"),
            [new TemplateParam("computationModelId", request.ComputationModelId)],
            [
                new Param("resolveToResourceType", request.ResolveToResourceType),
                new Param("resolveToResourceId", request.ResolveToResourceId),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeComputationModelExecutionSummaryResponse>(),
            DescribeComputationModelExecutionSummaryError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Computation Model Execution Summary
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeComputationModelExecutionSummaryResponse"/> of <see cref="DescribeComputationModelExecutionSummaryError"/> instance.</returns>
    /// <remarks>
    /// Retrieves information about the execution summary of a computation model.
    /// </remarks>
    public Task<ApiResult<DescribeComputationModelExecutionSummaryResponse, DescribeComputationModelExecutionSummaryError>> DescribeComputationModelExecutionSummaryAsResult(DescribeComputationModelExecutionSummaryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/computation-models/{computationModelId}/execution-summary"),
            [new TemplateParam("computationModelId", request.ComputationModelId)],
            [
                new Param("resolveToResourceType", request.ResolveToResourceType),
                new Param("resolveToResourceId", request.ResolveToResourceId),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeComputationModelExecutionSummaryResponse>(),
            DescribeComputationModelExecutionSummaryError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Capture Data
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetCaptureDataResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetCaptureDataError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves video data for a specific time range.
    /// </remarks>
    public Task<GetCaptureDataResponse> GetCaptureData(GetCaptureDataRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/workspaces/{workspaceName}/get-capture-data"),
            [new TemplateParam("workspaceName", request.WorkspaceName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GetCaptureDataResponse>(),
            GetCaptureDataError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Capture Data
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetCaptureDataResponse"/> of <see cref="GetCaptureDataError"/> instance.</returns>
    /// <remarks>
    /// Retrieves video data for a specific time range.
    /// </remarks>
    public Task<ApiResult<GetCaptureDataResponse, GetCaptureDataError>> GetCaptureDataAsResult(GetCaptureDataRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/workspaces/{workspaceName}/get-capture-data"),
            [new TemplateParam("workspaceName", request.WorkspaceName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GetCaptureDataResponse>(),
            GetCaptureDataError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Query Results
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetQueryResultsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetQueryResultsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves the paginated results of a query. Returns empty rows if the query is not yet complete.
    /// </remarks>
    public Task<GetQueryResultsResponse> GetQueryResults(GetQueryResultsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/workspaces/{workspaceName}/queries/{queryId}/results"),
            [new TemplateParam("workspaceName", request.WorkspaceName), new TemplateParam("queryId", request.QueryId)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetQueryResultsResponse>(),
            GetQueryResultsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Query Results
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetQueryResultsResponse"/> of <see cref="GetQueryResultsError"/> instance.</returns>
    /// <remarks>
    /// Retrieves the paginated results of a query. Returns empty rows if the query is not yet complete.
    /// </remarks>
    public Task<ApiResult<GetQueryResultsResponse, GetQueryResultsError>> GetQueryResultsAsResult(GetQueryResultsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/workspaces/{workspaceName}/queries/{queryId}/results"),
            [new TemplateParam("workspaceName", request.WorkspaceName), new TemplateParam("queryId", request.QueryId)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetQueryResultsResponse>(),
            GetQueryResultsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Search Results
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetSearchResultsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetSearchResultsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves the ranked results of a search, ordered by descending relevance score. Results are available only after the search has reached the SUCCEEDED status. Calling this on a search that exists but has not yet completed returns InvalidRequestException, while calling it on a search that does not exist returns ResourceNotFoundException. The response is paginated: when nextToken is present, pass it on a subsequent call to retrieve the next page.
    /// </remarks>
    public Task<GetSearchResultsResponse> GetSearchResults(GetSearchResultsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/workspaces/{workspaceName}/searches/{searchId}/results"),
            [
                new TemplateParam("searchId", request.SearchId),
                new TemplateParam("workspaceName", request.WorkspaceName),
            ],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetSearchResultsResponse>(),
            GetSearchResultsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Search Results
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetSearchResultsResponse"/> of <see cref="GetSearchResultsError"/> instance.</returns>
    /// <remarks>
    /// Retrieves the ranked results of a search, ordered by descending relevance score. Results are available only after the search has reached the SUCCEEDED status. Calling this on a search that exists but has not yet completed returns InvalidRequestException, while calling it on a search that does not exist returns ResourceNotFoundException. The response is paginated: when nextToken is present, pass it on a subsequent call to retrieve the next page.
    /// </remarks>
    public Task<ApiResult<GetSearchResultsResponse, GetSearchResultsError>> GetSearchResultsAsResult(GetSearchResultsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/workspaces/{workspaceName}/searches/{searchId}/results"),
            [
                new TemplateParam("searchId", request.SearchId),
                new TemplateParam("workspaceName", request.WorkspaceName),
            ],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetSearchResultsResponse>(),
            GetSearchResultsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Invoke Assistant
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="InvokeAssistantResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="InvokeAssistantError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Invokes SiteWise Assistant to start or continue a conversation.
    /// </remarks>
    public Task<InvokeAssistantResponse> InvokeAssistant(InvokeAssistantRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/assistant/invocation"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<InvokeAssistantResponse>(),
            InvokeAssistantError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Invoke Assistant
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="InvokeAssistantResponse"/> of <see cref="InvokeAssistantError"/> instance.</returns>
    /// <remarks>
    /// Invokes SiteWise Assistant to start or continue a conversation.
    /// </remarks>
    public Task<ApiResult<InvokeAssistantResponse, InvokeAssistantError>> InvokeAssistantAsResult(InvokeAssistantRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/assistant/invocation"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<InvokeAssistantResponse>(),
            InvokeAssistantError.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="ListAssetRelationships2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a paginated list of asset relationships for an asset. You can use this operation to identify an asset's root asset and all associated assets between that asset and its root.
    /// </remarks>
    public Task<ListAssetRelationshipsResponse> ListAssetRelationships2(ListAssetRelationships2Request request,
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
            ListAssetRelationships2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Asset Relationships
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListAssetRelationshipsResponse"/> of <see cref="ListAssetRelationships2Error"/> instance.</returns>
    /// <remarks>
    /// Retrieves a paginated list of asset relationships for an asset. You can use this operation to identify an asset's root asset and all associated assets between that asset and its root.
    /// </remarks>
    public Task<ApiResult<ListAssetRelationshipsResponse, ListAssetRelationships2Error>> ListAssetRelationships2AsResult(ListAssetRelationships2Request request,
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
            ListAssetRelationships2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Composition Relationships
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListCompositionRelationshipsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListCompositionRelationshipsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a paginated list of composition relationships for an asset model of type COMPONENT_MODEL.
    /// </remarks>
    public Task<ListCompositionRelationshipsResponse> ListCompositionRelationships(ListCompositionRelationshipsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/asset-models/{assetModelId}/composition-relationships"),
            [new TemplateParam("assetModelId", request.AssetModelId)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListCompositionRelationshipsResponse>(),
            ListCompositionRelationshipsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Composition Relationships
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListCompositionRelationshipsResponse"/> of <see cref="ListCompositionRelationshipsError"/> instance.</returns>
    /// <remarks>
    /// Retrieves a paginated list of composition relationships for an asset model of type COMPONENT_MODEL.
    /// </remarks>
    public Task<ApiResult<ListCompositionRelationshipsResponse, ListCompositionRelationshipsError>> ListCompositionRelationshipsAsResult(ListCompositionRelationshipsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/asset-models/{assetModelId}/composition-relationships"),
            [new TemplateParam("assetModelId", request.AssetModelId)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListCompositionRelationshipsResponse>(),
            ListCompositionRelationshipsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Computation Model Resolve To Resources
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListComputationModelResolveToResourcesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListComputationModelResolveToResourcesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all distinct resources that are resolved from the executed actions of the computation model.
    /// </remarks>
    public Task<ListComputationModelResolveToResourcesResponse> ListComputationModelResolveToResources(ListComputationModelResolveToResourcesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/computation-models/{computationModelId}/resolve-to-resources"),
            [new TemplateParam("computationModelId", request.ComputationModelId)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListComputationModelResolveToResourcesResponse>(),
            ListComputationModelResolveToResourcesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Computation Model Resolve To Resources
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListComputationModelResolveToResourcesResponse"/> of <see cref="ListComputationModelResolveToResourcesError"/> instance.</returns>
    /// <remarks>
    /// Lists all distinct resources that are resolved from the executed actions of the computation model.
    /// </remarks>
    public Task<ApiResult<ListComputationModelResolveToResourcesResponse, ListComputationModelResolveToResourcesError>> ListComputationModelResolveToResourcesAsResult(ListComputationModelResolveToResourcesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/computation-models/{computationModelId}/resolve-to-resources"),
            [new TemplateParam("computationModelId", request.ComputationModelId)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListComputationModelResolveToResourcesResponse>(),
            ListComputationModelResolveToResourcesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Dataset Data Segment Relationships
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListDatasetDataSegmentRelationshipsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListDatasetDataSegmentRelationshipsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a paginated list of data segment relationships for a session dataset. Use this operation to find the curated datasets that reference data segments of the specified session dataset. Use the nextToken parameter to retrieve additional results.
    /// </remarks>
    public Task<ListDatasetDataSegmentRelationshipsResponse> ListDatasetDataSegmentRelationships(ListDatasetDataSegmentRelationshipsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/datasets/{datasetId}/data-segment-relationships"),
            [new TemplateParam("datasetId", request.DatasetId)],
            [
                new Param("workspaceName", request.WorkspaceName),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListDatasetDataSegmentRelationshipsResponse>(),
            ListDatasetDataSegmentRelationshipsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Dataset Data Segment Relationships
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListDatasetDataSegmentRelationshipsResponse"/> of <see cref="ListDatasetDataSegmentRelationshipsError"/> instance.</returns>
    /// <remarks>
    /// Retrieves a paginated list of data segment relationships for a session dataset. Use this operation to find the curated datasets that reference data segments of the specified session dataset. Use the nextToken parameter to retrieve additional results.
    /// </remarks>
    public Task<ApiResult<ListDatasetDataSegmentRelationshipsResponse, ListDatasetDataSegmentRelationshipsError>> ListDatasetDataSegmentRelationshipsAsResult(ListDatasetDataSegmentRelationshipsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/datasets/{datasetId}/data-segment-relationships"),
            [new TemplateParam("datasetId", request.DatasetId)],
            [
                new Param("workspaceName", request.WorkspaceName),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListDatasetDataSegmentRelationshipsResponse>(),
            ListDatasetDataSegmentRelationshipsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
