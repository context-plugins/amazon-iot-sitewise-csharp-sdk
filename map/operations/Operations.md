<!-- Generated file — do not edit; regenerated with the SDK. -->

# Operations — operations

Accessor: `client.Operations` · Source: `src/AmazonIotSitewise/Api/Operations.cs` · 9 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DescribeComputationModelExecutionSummary

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeComputationModelExecutionSummary(DescribeComputationModelExecutionSummaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ComputationModelId`
- **Query params (wire ← C#)**: `resolveToResourceType` ← `ResolveToResourceType`, `resolveToResourceId` ← `ResolveToResourceId`
- **Returns**: `DescribeComputationModelExecutionSummaryResponse`
- **Result**: `Task<ApiResult<DescribeComputationModelExecutionSummaryResponse, DescribeComputationModelExecutionSummaryError>> DescribeComputationModelExecutionSummaryAsResult(DescribeComputationModelExecutionSummaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeComputationModelExecutionSummaryError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeComputationModelExecutionSummaryRequest` | `src/AmazonIotSitewise/Requests/Operations/DescribeComputationModelExecutionSummaryRequest.cs` |
| `ResolveToResourceType` | `src/AmazonIotSitewise/Models/Enums/ResolveToResourceType.cs` |
| `DescribeComputationModelExecutionSummaryResponse` | `src/AmazonIotSitewise/Models/DescribeComputationModelExecutionSummaryResponse.cs` |
| `DescribeComputationModelExecutionSummaryError` | `src/AmazonIotSitewise/Errors/DescribeComputationModelExecutionSummaryError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### GetCaptureData

- **Auth**: `options.Sigv4`
- **Signature**: `GetCaptureData(GetCaptureDataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceName`
- **Returns**: `GetCaptureDataResponse`
- **Result**: `Task<ApiResult<GetCaptureDataResponse, GetCaptureDataError>> GetCaptureDataAsResult(GetCaptureDataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetCaptureDataError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCaptureDataRequest` | `src/AmazonIotSitewise/Requests/Operations/GetCaptureDataRequest.cs` |
| `WorkspacesGetCaptureDataRequest` | `src/AmazonIotSitewise/Models/WorkspacesGetCaptureDataRequest.cs` |
| `GetCaptureDataResponse` | `src/AmazonIotSitewise/Models/GetCaptureDataResponse.cs` |
| `GetCaptureDataError` | `src/AmazonIotSitewise/Errors/GetCaptureDataError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonIotSitewise/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### GetQueryResults

- **Auth**: `options.Sigv4`
- **Signature**: `GetQueryResults(GetQueryResultsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceName`, `QueryId`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `GetQueryResultsResponse`
- **Result**: `Task<ApiResult<GetQueryResultsResponse, GetQueryResultsError>> GetQueryResultsAsResult(GetQueryResultsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetQueryResultsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetQueryResultsRequest` | `src/AmazonIotSitewise/Requests/Operations/GetQueryResultsRequest.cs` |
| `GetQueryResultsResponse` | `src/AmazonIotSitewise/Models/GetQueryResultsResponse.cs` |
| `GetQueryResultsError` | `src/AmazonIotSitewise/Errors/GetQueryResultsError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonIotSitewise/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### GetSearchResults

- **Auth**: `options.Sigv4`
- **Signature**: `GetSearchResults(GetSearchResultsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SearchId`, `WorkspaceName`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `GetSearchResultsResponse`
- **Result**: `Task<ApiResult<GetSearchResultsResponse, GetSearchResultsError>> GetSearchResultsAsResult(GetSearchResultsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetSearchResultsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSearchResultsRequest` | `src/AmazonIotSitewise/Requests/Operations/GetSearchResultsRequest.cs` |
| `GetSearchResultsResponse` | `src/AmazonIotSitewise/Models/GetSearchResultsResponse.cs` |
| `GetSearchResultsError` | `src/AmazonIotSitewise/Errors/GetSearchResultsError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonIotSitewise/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### InvokeAssistant

- **Auth**: `options.Sigv4`
- **Signature**: `InvokeAssistant(InvokeAssistantRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `InvokeAssistantResponse`
- **Result**: `Task<ApiResult<InvokeAssistantResponse, InvokeAssistantError>> InvokeAssistantAsResult(InvokeAssistantRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<InvokeAssistantError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictingOperationException([NotNullWhen(true)] out ConflictingOperationException? value)` [409] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [410] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `InvokeAssistantRequest` | `src/AmazonIotSitewise/Requests/Operations/InvokeAssistantRequest.cs` |
| `AssistantInvocationRequest` | `src/AmazonIotSitewise/Models/AssistantInvocationRequest.cs` |
| `InvokeAssistantResponse` | `src/AmazonIotSitewise/Models/InvokeAssistantResponse.cs` |
| `InvokeAssistantError` | `src/AmazonIotSitewise/Errors/InvokeAssistantError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonIotSitewise/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ConflictingOperationException` | `src/AmazonIotSitewise/Models/ConflictingOperationException.cs` |
| `LimitExceededException` | `src/AmazonIotSitewise/Models/LimitExceededException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### ListAssetRelationships2

- **Auth**: `options.Sigv4`
- **Signature**: `ListAssetRelationships2(ListAssetRelationships2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AssetId`, `TraversalType`
- **Query params (wire ← C#)**: `traversalType` ← `TraversalType`, `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListAssetRelationshipsResponse`
- **Result**: `Task<ApiResult<ListAssetRelationshipsResponse, ListAssetRelationships2Error>> ListAssetRelationships2AsResult(ListAssetRelationships2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListAssetRelationships2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAssetRelationships2Request` | `src/AmazonIotSitewise/Requests/Operations/ListAssetRelationships2Request.cs` |
| `TraversalType` | `src/AmazonIotSitewise/Models/Enums/TraversalType.cs` |
| `ListAssetRelationshipsResponse` | `src/AmazonIotSitewise/Models/ListAssetRelationshipsResponse.cs` |
| `ListAssetRelationships2Error` | `src/AmazonIotSitewise/Errors/ListAssetRelationships2Error.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### ListCompositionRelationships

- **Auth**: `options.Sigv4`
- **Signature**: `ListCompositionRelationships(ListCompositionRelationshipsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AssetModelId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListCompositionRelationshipsResponse`
- **Result**: `Task<ApiResult<ListCompositionRelationshipsResponse, ListCompositionRelationshipsError>> ListCompositionRelationshipsAsResult(ListCompositionRelationshipsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListCompositionRelationshipsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCompositionRelationshipsRequest` | `src/AmazonIotSitewise/Requests/Operations/ListCompositionRelationshipsRequest.cs` |
| `ListCompositionRelationshipsResponse` | `src/AmazonIotSitewise/Models/ListCompositionRelationshipsResponse.cs` |
| `ListCompositionRelationshipsError` | `src/AmazonIotSitewise/Errors/ListCompositionRelationshipsError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### ListComputationModelResolveToResources

- **Auth**: `options.Sigv4`
- **Signature**: `ListComputationModelResolveToResources(ListComputationModelResolveToResourcesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ComputationModelId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListComputationModelResolveToResourcesResponse`
- **Result**: `Task<ApiResult<ListComputationModelResolveToResourcesResponse, ListComputationModelResolveToResourcesError>> ListComputationModelResolveToResourcesAsResult(ListComputationModelResolveToResourcesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListComputationModelResolveToResourcesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListComputationModelResolveToResourcesRequest` | `src/AmazonIotSitewise/Requests/Operations/ListComputationModelResolveToResourcesRequest.cs` |
| `ListComputationModelResolveToResourcesResponse` | `src/AmazonIotSitewise/Models/ListComputationModelResolveToResourcesResponse.cs` |
| `ListComputationModelResolveToResourcesError` | `src/AmazonIotSitewise/Errors/ListComputationModelResolveToResourcesError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### ListDatasetDataSegmentRelationships

- **Auth**: `options.Sigv4`
- **Signature**: `ListDatasetDataSegmentRelationships(ListDatasetDataSegmentRelationshipsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DatasetId`, `WorkspaceName`
- **Query params (wire ← C#)**: `workspaceName` ← `WorkspaceName`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListDatasetDataSegmentRelationshipsResponse`
- **Result**: `Task<ApiResult<ListDatasetDataSegmentRelationshipsResponse, ListDatasetDataSegmentRelationshipsError>> ListDatasetDataSegmentRelationshipsAsResult(ListDatasetDataSegmentRelationshipsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListDatasetDataSegmentRelationshipsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDatasetDataSegmentRelationshipsRequest` | `src/AmazonIotSitewise/Requests/Operations/ListDatasetDataSegmentRelationshipsRequest.cs` |
| `ListDatasetDataSegmentRelationshipsResponse` | `src/AmazonIotSitewise/Models/ListDatasetDataSegmentRelationshipsResponse.cs` |
| `ListDatasetDataSegmentRelationshipsError` | `src/AmazonIotSitewise/Errors/ListDatasetDataSegmentRelationshipsError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

