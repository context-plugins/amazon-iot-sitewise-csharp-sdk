<!-- Generated file — do not edit; regenerated with the SDK. -->

# ComputationModels — operations

Accessor: `client.ComputationModels` · Source: `src/AmazonIotSitewise/Api/ComputationModels.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateComputationModel

- **Auth**: `options.Sigv4`
- **Signature**: `CreateComputationModel(CreateComputationModelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateComputationModelResponse`
- **Result**: `Task<ApiResult<CreateComputationModelResponse, CreateComputationModelError>> CreateComputationModelAsResult(CreateComputationModelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateComputationModelError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictingOperationException([NotNullWhen(true)] out ConflictingOperationException? value)` [409] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [410] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateComputationModelRequest` | `src/AmazonIotSitewise/Requests/ComputationModels/CreateComputationModelRequest.cs` |
| `ComputationModelsRequest` | `src/AmazonIotSitewise/Models/ComputationModelsRequest.cs` |
| `CreateComputationModelResponse` | `src/AmazonIotSitewise/Models/CreateComputationModelResponse.cs` |
| `CreateComputationModelError` | `src/AmazonIotSitewise/Errors/CreateComputationModelError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ConflictingOperationException` | `src/AmazonIotSitewise/Models/ConflictingOperationException.cs` |
| `LimitExceededException` | `src/AmazonIotSitewise/Models/LimitExceededException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### DeleteComputationModel

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteComputationModel(DeleteComputationModelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ComputationModelId`
- **Query params (wire ← C#)**: `clientToken` ← `ClientToken`
- **Returns**: `DeleteComputationModelResponse`
- **Result**: `Task<ApiResult<DeleteComputationModelResponse, DeleteComputationModelError>> DeleteComputationModelAsResult(DeleteComputationModelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteComputationModelError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictingOperationException([NotNullWhen(true)] out ConflictingOperationException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteComputationModelRequest` | `src/AmazonIotSitewise/Requests/ComputationModels/DeleteComputationModelRequest.cs` |
| `DeleteComputationModelResponse` | `src/AmazonIotSitewise/Models/DeleteComputationModelResponse.cs` |
| `DeleteComputationModelError` | `src/AmazonIotSitewise/Errors/DeleteComputationModelError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ConflictingOperationException` | `src/AmazonIotSitewise/Models/ConflictingOperationException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### DescribeComputationModel

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeComputationModel(DescribeComputationModelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ComputationModelId`
- **Query params (wire ← C#)**: `computationModelVersion` ← `ComputationModelVersion`
- **Returns**: `DescribeComputationModelResponse`
- **Result**: `Task<ApiResult<DescribeComputationModelResponse, DescribeComputationModelError>> DescribeComputationModelAsResult(DescribeComputationModelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeComputationModelError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeComputationModelRequest` | `src/AmazonIotSitewise/Requests/ComputationModels/DescribeComputationModelRequest.cs` |
| `DescribeComputationModelResponse` | `src/AmazonIotSitewise/Models/DescribeComputationModelResponse.cs` |
| `DescribeComputationModelError` | `src/AmazonIotSitewise/Errors/DescribeComputationModelError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### ListComputationModelDataBindingUsages

- **Auth**: `options.Sigv4`
- **Signature**: `ListComputationModelDataBindingUsages(ListComputationModelDataBindingUsagesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListComputationModelDataBindingUsagesResponse`
- **Result**: `Task<ApiResult<ListComputationModelDataBindingUsagesResponse, ListComputationModelDataBindingUsagesError>> ListComputationModelDataBindingUsagesAsResult(ListComputationModelDataBindingUsagesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListComputationModelDataBindingUsagesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListComputationModelDataBindingUsagesRequest` | `src/AmazonIotSitewise/Requests/ComputationModels/ListComputationModelDataBindingUsagesRequest.cs` |
| `ComputationModelsDataBindingUsagesRequest` | `src/AmazonIotSitewise/Models/ComputationModelsDataBindingUsagesRequest.cs` |
| `ListComputationModelDataBindingUsagesResponse` | `src/AmazonIotSitewise/Models/ListComputationModelDataBindingUsagesResponse.cs` |
| `ListComputationModelDataBindingUsagesError` | `src/AmazonIotSitewise/Errors/ListComputationModelDataBindingUsagesError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### ListComputationModels

- **Auth**: `options.Sigv4`
- **Signature**: `ListComputationModels(ListComputationModelsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `computationModelType` ← `ComputationModelType`, `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListComputationModelsResponse`
- **Result**: `Task<ApiResult<ListComputationModelsResponse, ListComputationModelsError>> ListComputationModelsAsResult(ListComputationModelsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListComputationModelsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListComputationModelsRequest` | `src/AmazonIotSitewise/Requests/ComputationModels/ListComputationModelsRequest.cs` |
| `ComputationModelType` | `src/AmazonIotSitewise/Models/Enums/ComputationModelType.cs` |
| `ListComputationModelsResponse` | `src/AmazonIotSitewise/Models/ListComputationModelsResponse.cs` |
| `ListComputationModelsError` | `src/AmazonIotSitewise/Errors/ListComputationModelsError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### UpdateComputationModel

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateComputationModel(UpdateComputationModelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ComputationModelId`
- **Returns**: `UpdateComputationModelResponse`
- **Result**: `Task<ApiResult<UpdateComputationModelResponse, UpdateComputationModelError>> UpdateComputationModelAsResult(UpdateComputationModelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateComputationModelError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictingOperationException([NotNullWhen(true)] out ConflictingOperationException? value)` [409] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [410] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateComputationModelRequest` | `src/AmazonIotSitewise/Requests/ComputationModels/UpdateComputationModelRequest.cs` |
| `ComputationModelsRequestUpdateComputationModel` | `src/AmazonIotSitewise/Models/ComputationModelsRequestUpdateComputationModel.cs` |
| `UpdateComputationModelResponse` | `src/AmazonIotSitewise/Models/UpdateComputationModelResponse.cs` |
| `UpdateComputationModelError` | `src/AmazonIotSitewise/Errors/UpdateComputationModelError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ConflictingOperationException` | `src/AmazonIotSitewise/Models/ConflictingOperationException.cs` |
| `LimitExceededException` | `src/AmazonIotSitewise/Models/LimitExceededException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

