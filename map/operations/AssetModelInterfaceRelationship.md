<!-- Generated file — do not edit; regenerated with the SDK. -->

# AssetModelInterfaceRelationship — operations

Accessor: `client.AssetModelInterfaceRelationship` · Source: `src/AmazonIotSitewise/Api/AssetModelInterfaceRelationship.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteAssetModelInterfaceRelationship

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteAssetModelInterfaceRelationship(DeleteAssetModelInterfaceRelationshipRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AssetModelId`, `InterfaceAssetModelId`
- **Query params (wire ← C#)**: `clientToken` ← `ClientToken`
- **Returns**: `DeleteAssetModelInterfaceRelationshipResponse`
- **Result**: `Task<ApiResult<DeleteAssetModelInterfaceRelationshipResponse, DeleteAssetModelInterfaceRelationshipError>> DeleteAssetModelInterfaceRelationshipAsResult(DeleteAssetModelInterfaceRelationshipRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteAssetModelInterfaceRelationshipError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictingOperationException([NotNullWhen(true)] out ConflictingOperationException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAssetModelInterfaceRelationshipRequest` | `src/AmazonIotSitewise/Requests/AssetModelInterfaceRelationship/DeleteAssetModelInterfaceRelationshipRequest.cs` |
| `DeleteAssetModelInterfaceRelationshipResponse` | `src/AmazonIotSitewise/Models/DeleteAssetModelInterfaceRelationshipResponse.cs` |
| `DeleteAssetModelInterfaceRelationshipError` | `src/AmazonIotSitewise/Errors/DeleteAssetModelInterfaceRelationshipError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ConflictingOperationException` | `src/AmazonIotSitewise/Models/ConflictingOperationException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### DescribeAssetModelInterfaceRelationship

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeAssetModelInterfaceRelationship(DescribeAssetModelInterfaceRelationshipRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AssetModelId`, `InterfaceAssetModelId`
- **Returns**: `DescribeAssetModelInterfaceRelationshipResponse`
- **Result**: `Task<ApiResult<DescribeAssetModelInterfaceRelationshipResponse, DescribeAssetModelInterfaceRelationshipError>> DescribeAssetModelInterfaceRelationshipAsResult(DescribeAssetModelInterfaceRelationshipRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeAssetModelInterfaceRelationshipError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeAssetModelInterfaceRelationshipRequest` | `src/AmazonIotSitewise/Requests/AssetModelInterfaceRelationship/DescribeAssetModelInterfaceRelationshipRequest.cs` |
| `DescribeAssetModelInterfaceRelationshipResponse` | `src/AmazonIotSitewise/Models/DescribeAssetModelInterfaceRelationshipResponse.cs` |
| `DescribeAssetModelInterfaceRelationshipError` | `src/AmazonIotSitewise/Errors/DescribeAssetModelInterfaceRelationshipError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### PutAssetModelInterfaceRelationship

- **Auth**: `options.Sigv4`
- **Signature**: `PutAssetModelInterfaceRelationship(PutAssetModelInterfaceRelationshipRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AssetModelId`, `InterfaceAssetModelId`
- **Returns**: `PutAssetModelInterfaceRelationshipResponse`
- **Result**: `Task<ApiResult<PutAssetModelInterfaceRelationshipResponse, PutAssetModelInterfaceRelationshipError>> PutAssetModelInterfaceRelationshipAsResult(PutAssetModelInterfaceRelationshipRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutAssetModelInterfaceRelationshipError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictingOperationException([NotNullWhen(true)] out ConflictingOperationException? value)` [409] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [410] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutAssetModelInterfaceRelationshipRequest` | `src/AmazonIotSitewise/Requests/AssetModelInterfaceRelationship/PutAssetModelInterfaceRelationshipRequest.cs` |
| `AssetModelsInterfaceAssetModelInterfaceRelationshipRequest` | `src/AmazonIotSitewise/Models/AssetModelsInterfaceAssetModelInterfaceRelationshipRequest.cs` |
| `PutAssetModelInterfaceRelationshipResponse` | `src/AmazonIotSitewise/Models/PutAssetModelInterfaceRelationshipResponse.cs` |
| `PutAssetModelInterfaceRelationshipError` | `src/AmazonIotSitewise/Errors/PutAssetModelInterfaceRelationshipError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ConflictingOperationException` | `src/AmazonIotSitewise/Models/ConflictingOperationException.cs` |
| `LimitExceededException` | `src/AmazonIotSitewise/Models/LimitExceededException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

