<!-- Generated file — do not edit; regenerated with the SDK. -->

# AssetModels — operations

Accessor: `client.AssetModels` · Source: `src/AmazonIotSitewise/Api/AssetModels.cs` · 7 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateAssetModel

- **Auth**: `options.Sigv4`
- **Signature**: `CreateAssetModel(CreateAssetModelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateAssetModelResponse`
- **Result**: `Task<ApiResult<CreateAssetModelResponse, CreateAssetModelError>> CreateAssetModelAsResult(CreateAssetModelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateAssetModelError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictingOperationException([NotNullWhen(true)] out ConflictingOperationException? value)` [409] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [410] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateAssetModelRequest` | `src/AmazonIotSitewise/Requests/AssetModels/CreateAssetModelRequest.cs` |
| `AssetModelsRequest` | `src/AmazonIotSitewise/Models/AssetModelsRequest.cs` |
| `CreateAssetModelResponse` | `src/AmazonIotSitewise/Models/CreateAssetModelResponse.cs` |
| `CreateAssetModelError` | `src/AmazonIotSitewise/Errors/CreateAssetModelError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ConflictingOperationException` | `src/AmazonIotSitewise/Models/ConflictingOperationException.cs` |
| `LimitExceededException` | `src/AmazonIotSitewise/Models/LimitExceededException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### DeleteAssetModel

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteAssetModel(DeleteAssetModelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AssetModelId`
- **Query params (wire ← C#)**: `clientToken` ← `ClientToken`
- **Returns**: `DeleteAssetModelResponse`
- **Result**: `Task<ApiResult<DeleteAssetModelResponse, DeleteAssetModelError>> DeleteAssetModelAsResult(DeleteAssetModelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteAssetModelError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictingOperationException([NotNullWhen(true)] out ConflictingOperationException? value)` [409] · `TryGetPreconditionFailedException([NotNullWhen(true)] out PreconditionFailedException? value)` [412] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAssetModelRequest` | `src/AmazonIotSitewise/Requests/AssetModels/DeleteAssetModelRequest.cs` |
| `MatchForVersionType` | `src/AmazonIotSitewise/Models/Enums/MatchForVersionType.cs` |
| `DeleteAssetModelResponse` | `src/AmazonIotSitewise/Models/DeleteAssetModelResponse.cs` |
| `DeleteAssetModelError` | `src/AmazonIotSitewise/Errors/DeleteAssetModelError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ConflictingOperationException` | `src/AmazonIotSitewise/Models/ConflictingOperationException.cs` |
| `PreconditionFailedException` | `src/AmazonIotSitewise/Models/PreconditionFailedException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### DescribeAssetModel

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeAssetModel(DescribeAssetModelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AssetModelId`
- **Query params (wire ← C#)**: `excludeProperties` ← `ExcludeProperties`, `assetModelVersion` ← `AssetModelVersion`
- **Returns**: `DescribeAssetModelResponse`
- **Result**: `Task<ApiResult<DescribeAssetModelResponse, DescribeAssetModelError>> DescribeAssetModelAsResult(DescribeAssetModelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeAssetModelError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeAssetModelRequest` | `src/AmazonIotSitewise/Requests/AssetModels/DescribeAssetModelRequest.cs` |
| `DescribeAssetModelResponse` | `src/AmazonIotSitewise/Models/DescribeAssetModelResponse.cs` |
| `DescribeAssetModelError` | `src/AmazonIotSitewise/Errors/DescribeAssetModelError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### ListAssetModelProperties

- **Auth**: `options.Sigv4`
- **Signature**: `ListAssetModelProperties(ListAssetModelPropertiesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AssetModelId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`, `filter` ← `Filter`, `assetModelVersion` ← `AssetModelVersion`
- **Returns**: `ListAssetModelPropertiesResponse`
- **Result**: `Task<ApiResult<ListAssetModelPropertiesResponse, ListAssetModelPropertiesError>> ListAssetModelPropertiesAsResult(ListAssetModelPropertiesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListAssetModelPropertiesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAssetModelPropertiesRequest` | `src/AmazonIotSitewise/Requests/AssetModels/ListAssetModelPropertiesRequest.cs` |
| `Filter` | `src/AmazonIotSitewise/Models/Enums/Filter.cs` |
| `ListAssetModelPropertiesResponse` | `src/AmazonIotSitewise/Models/ListAssetModelPropertiesResponse.cs` |
| `ListAssetModelPropertiesError` | `src/AmazonIotSitewise/Errors/ListAssetModelPropertiesError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### ListAssetModels

- **Auth**: `options.Sigv4`
- **Signature**: `ListAssetModels(ListAssetModelsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `assetModelTypes` ← `AssetModelTypes`, `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`, `assetModelVersion` ← `AssetModelVersion`
- **Returns**: `ListAssetModelsResponse`
- **Result**: `Task<ApiResult<ListAssetModelsResponse, ListAssetModelsError>> ListAssetModelsAsResult(ListAssetModelsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListAssetModelsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAssetModelsRequest` | `src/AmazonIotSitewise/Requests/AssetModels/ListAssetModelsRequest.cs` |
| `AssetModelTypeListAssetModels` | `src/AmazonIotSitewise/Models/Enums/AssetModelTypeListAssetModels.cs` |
| `ListAssetModelsResponse` | `src/AmazonIotSitewise/Models/ListAssetModelsResponse.cs` |
| `ListAssetModelsError` | `src/AmazonIotSitewise/Errors/ListAssetModelsError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### ListInterfaceRelationships

- **Auth**: `options.Sigv4`
- **Signature**: `ListInterfaceRelationships(ListInterfaceRelationshipsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InterfaceAssetModelId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListInterfaceRelationshipsResponse`
- **Result**: `Task<ApiResult<ListInterfaceRelationshipsResponse, ListInterfaceRelationshipsError>> ListInterfaceRelationshipsAsResult(ListInterfaceRelationshipsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListInterfaceRelationshipsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListInterfaceRelationshipsRequest` | `src/AmazonIotSitewise/Requests/AssetModels/ListInterfaceRelationshipsRequest.cs` |
| `ListInterfaceRelationshipsResponse` | `src/AmazonIotSitewise/Models/ListInterfaceRelationshipsResponse.cs` |
| `ListInterfaceRelationshipsError` | `src/AmazonIotSitewise/Errors/ListInterfaceRelationshipsError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### UpdateAssetModel

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateAssetModel(UpdateAssetModelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AssetModelId`
- **Returns**: `UpdateAssetModelResponse`
- **Result**: `Task<ApiResult<UpdateAssetModelResponse, UpdateAssetModelError>> UpdateAssetModelAsResult(UpdateAssetModelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateAssetModelError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictingOperationException([NotNullWhen(true)] out ConflictingOperationException? value)` [409] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [410] · `TryGetPreconditionFailedException([NotNullWhen(true)] out PreconditionFailedException? value)` [412] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateAssetModelRequest` | `src/AmazonIotSitewise/Requests/AssetModels/UpdateAssetModelRequest.cs` |
| `MatchForVersionType` | `src/AmazonIotSitewise/Models/Enums/MatchForVersionType.cs` |
| `AssetModelsRequestUpdateAssetModel` | `src/AmazonIotSitewise/Models/AssetModelsRequestUpdateAssetModel.cs` |
| `UpdateAssetModelResponse` | `src/AmazonIotSitewise/Models/UpdateAssetModelResponse.cs` |
| `UpdateAssetModelError` | `src/AmazonIotSitewise/Errors/UpdateAssetModelError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ConflictingOperationException` | `src/AmazonIotSitewise/Models/ConflictingOperationException.cs` |
| `LimitExceededException` | `src/AmazonIotSitewise/Models/LimitExceededException.cs` |
| `PreconditionFailedException` | `src/AmazonIotSitewise/Models/PreconditionFailedException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

