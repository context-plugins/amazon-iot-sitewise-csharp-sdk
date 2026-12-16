<!-- Generated file — do not edit; regenerated with the SDK. -->

# CompositeModels — operations

Accessor: `client.CompositeModels` · Source: `src/AmazonIotSitewise/Api/CompositeModels.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateAssetModelCompositeModel

- **Auth**: `options.Sigv4`
- **Signature**: `CreateAssetModelCompositeModel(CreateAssetModelCompositeModelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AssetModelId`
- **Returns**: `CreateAssetModelCompositeModelResponse`
- **Result**: `Task<ApiResult<CreateAssetModelCompositeModelResponse, CreateAssetModelCompositeModelError>> CreateAssetModelCompositeModelAsResult(CreateAssetModelCompositeModelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateAssetModelCompositeModelError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictingOperationException([NotNullWhen(true)] out ConflictingOperationException? value)` [409] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [410] · `TryGetPreconditionFailedException([NotNullWhen(true)] out PreconditionFailedException? value)` [412] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateAssetModelCompositeModelRequest` | `src/AmazonIotSitewise/Requests/CompositeModels/CreateAssetModelCompositeModelRequest.cs` |
| `MatchForVersionType` | `src/AmazonIotSitewise/Models/Enums/MatchForVersionType.cs` |
| `AssetModelsCompositeModelsRequest` | `src/AmazonIotSitewise/Models/AssetModelsCompositeModelsRequest.cs` |
| `CreateAssetModelCompositeModelResponse` | `src/AmazonIotSitewise/Models/CreateAssetModelCompositeModelResponse.cs` |
| `CreateAssetModelCompositeModelError` | `src/AmazonIotSitewise/Errors/CreateAssetModelCompositeModelError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ConflictingOperationException` | `src/AmazonIotSitewise/Models/ConflictingOperationException.cs` |
| `LimitExceededException` | `src/AmazonIotSitewise/Models/LimitExceededException.cs` |
| `PreconditionFailedException` | `src/AmazonIotSitewise/Models/PreconditionFailedException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### DeleteAssetModelCompositeModel

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteAssetModelCompositeModel(DeleteAssetModelCompositeModelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AssetModelId`, `AssetModelCompositeModelId`
- **Query params (wire ← C#)**: `clientToken` ← `ClientToken`
- **Returns**: `DeleteAssetModelCompositeModelResponse`
- **Result**: `Task<ApiResult<DeleteAssetModelCompositeModelResponse, DeleteAssetModelCompositeModelError>> DeleteAssetModelCompositeModelAsResult(DeleteAssetModelCompositeModelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteAssetModelCompositeModelError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictingOperationException([NotNullWhen(true)] out ConflictingOperationException? value)` [409] · `TryGetPreconditionFailedException([NotNullWhen(true)] out PreconditionFailedException? value)` [412] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAssetModelCompositeModelRequest` | `src/AmazonIotSitewise/Requests/CompositeModels/DeleteAssetModelCompositeModelRequest.cs` |
| `MatchForVersionType` | `src/AmazonIotSitewise/Models/Enums/MatchForVersionType.cs` |
| `DeleteAssetModelCompositeModelResponse` | `src/AmazonIotSitewise/Models/DeleteAssetModelCompositeModelResponse.cs` |
| `DeleteAssetModelCompositeModelError` | `src/AmazonIotSitewise/Errors/DeleteAssetModelCompositeModelError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ConflictingOperationException` | `src/AmazonIotSitewise/Models/ConflictingOperationException.cs` |
| `PreconditionFailedException` | `src/AmazonIotSitewise/Models/PreconditionFailedException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### DescribeAssetCompositeModel

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeAssetCompositeModel(DescribeAssetCompositeModelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AssetId`, `AssetCompositeModelId`
- **Returns**: `DescribeAssetCompositeModelResponse`
- **Result**: `Task<ApiResult<DescribeAssetCompositeModelResponse, DescribeAssetCompositeModelError>> DescribeAssetCompositeModelAsResult(DescribeAssetCompositeModelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeAssetCompositeModelError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeAssetCompositeModelRequest` | `src/AmazonIotSitewise/Requests/CompositeModels/DescribeAssetCompositeModelRequest.cs` |
| `DescribeAssetCompositeModelResponse` | `src/AmazonIotSitewise/Models/DescribeAssetCompositeModelResponse.cs` |
| `DescribeAssetCompositeModelError` | `src/AmazonIotSitewise/Errors/DescribeAssetCompositeModelError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### DescribeAssetModelCompositeModel

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeAssetModelCompositeModel(DescribeAssetModelCompositeModelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AssetModelId`, `AssetModelCompositeModelId`
- **Query params (wire ← C#)**: `assetModelVersion` ← `AssetModelVersion`
- **Returns**: `DescribeAssetModelCompositeModelResponse`
- **Result**: `Task<ApiResult<DescribeAssetModelCompositeModelResponse, DescribeAssetModelCompositeModelError>> DescribeAssetModelCompositeModelAsResult(DescribeAssetModelCompositeModelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeAssetModelCompositeModelError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeAssetModelCompositeModelRequest` | `src/AmazonIotSitewise/Requests/CompositeModels/DescribeAssetModelCompositeModelRequest.cs` |
| `DescribeAssetModelCompositeModelResponse` | `src/AmazonIotSitewise/Models/DescribeAssetModelCompositeModelResponse.cs` |
| `DescribeAssetModelCompositeModelError` | `src/AmazonIotSitewise/Errors/DescribeAssetModelCompositeModelError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### ListAssetModelCompositeModels

- **Auth**: `options.Sigv4`
- **Signature**: `ListAssetModelCompositeModels(ListAssetModelCompositeModelsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AssetModelId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`, `assetModelVersion` ← `AssetModelVersion`
- **Returns**: `ListAssetModelCompositeModelsResponse`
- **Result**: `Task<ApiResult<ListAssetModelCompositeModelsResponse, ListAssetModelCompositeModelsError>> ListAssetModelCompositeModelsAsResult(ListAssetModelCompositeModelsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListAssetModelCompositeModelsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAssetModelCompositeModelsRequest` | `src/AmazonIotSitewise/Requests/CompositeModels/ListAssetModelCompositeModelsRequest.cs` |
| `ListAssetModelCompositeModelsResponse` | `src/AmazonIotSitewise/Models/ListAssetModelCompositeModelsResponse.cs` |
| `ListAssetModelCompositeModelsError` | `src/AmazonIotSitewise/Errors/ListAssetModelCompositeModelsError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### UpdateAssetModelCompositeModel

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateAssetModelCompositeModel(UpdateAssetModelCompositeModelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AssetModelId`, `AssetModelCompositeModelId`
- **Returns**: `UpdateAssetModelCompositeModelResponse`
- **Result**: `Task<ApiResult<UpdateAssetModelCompositeModelResponse, UpdateAssetModelCompositeModelError>> UpdateAssetModelCompositeModelAsResult(UpdateAssetModelCompositeModelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateAssetModelCompositeModelError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictingOperationException([NotNullWhen(true)] out ConflictingOperationException? value)` [409] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [410] · `TryGetPreconditionFailedException([NotNullWhen(true)] out PreconditionFailedException? value)` [412] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateAssetModelCompositeModelRequest` | `src/AmazonIotSitewise/Requests/CompositeModels/UpdateAssetModelCompositeModelRequest.cs` |
| `MatchForVersionType` | `src/AmazonIotSitewise/Models/Enums/MatchForVersionType.cs` |
| `AssetModelsCompositeModelsRequestUpdateAssetModelCompositeModel` | `src/AmazonIotSitewise/Models/AssetModelsCompositeModelsRequestUpdateAssetModelCompositeModel.cs` |
| `UpdateAssetModelCompositeModelResponse` | `src/AmazonIotSitewise/Models/UpdateAssetModelCompositeModelResponse.cs` |
| `UpdateAssetModelCompositeModelError` | `src/AmazonIotSitewise/Errors/UpdateAssetModelCompositeModelError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ConflictingOperationException` | `src/AmazonIotSitewise/Models/ConflictingOperationException.cs` |
| `LimitExceededException` | `src/AmazonIotSitewise/Models/LimitExceededException.cs` |
| `PreconditionFailedException` | `src/AmazonIotSitewise/Models/PreconditionFailedException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

