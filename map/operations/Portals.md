<!-- Generated file — do not edit; regenerated with the SDK. -->

# Portals — operations

Accessor: `client.Portals` · Source: `src/AmazonIotSitewise/Api/Portals.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreatePortal

- **Auth**: `options.Sigv4`
- **Signature**: `CreatePortal(CreatePortalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreatePortalResponse`
- **Result**: `Task<ApiResult<CreatePortalResponse, CreatePortalError>> CreatePortalAsResult(CreatePortalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreatePortalError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [410] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreatePortalRequest` | `src/AmazonIotSitewise/Requests/Portals/CreatePortalRequest.cs` |
| `PortalsRequest` | `src/AmazonIotSitewise/Models/PortalsRequest.cs` |
| `CreatePortalResponse` | `src/AmazonIotSitewise/Models/CreatePortalResponse.cs` |
| `CreatePortalError` | `src/AmazonIotSitewise/Errors/CreatePortalError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `LimitExceededException` | `src/AmazonIotSitewise/Models/LimitExceededException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### DeletePortal

- **Auth**: `options.Sigv4`
- **Signature**: `DeletePortal(DeletePortalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PortalId`
- **Query params (wire ← C#)**: `clientToken` ← `ClientToken`
- **Returns**: `DeletePortalResponse`
- **Result**: `Task<ApiResult<DeletePortalResponse, DeletePortalError>> DeletePortalAsResult(DeletePortalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeletePortalError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictingOperationException([NotNullWhen(true)] out ConflictingOperationException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeletePortalRequest` | `src/AmazonIotSitewise/Requests/Portals/DeletePortalRequest.cs` |
| `DeletePortalResponse` | `src/AmazonIotSitewise/Models/DeletePortalResponse.cs` |
| `DeletePortalError` | `src/AmazonIotSitewise/Errors/DeletePortalError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ConflictingOperationException` | `src/AmazonIotSitewise/Models/ConflictingOperationException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### DescribePortal

- **Auth**: `options.Sigv4`
- **Signature**: `DescribePortal(DescribePortalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PortalId`
- **Returns**: `DescribePortalResponse`
- **Result**: `Task<ApiResult<DescribePortalResponse, DescribePortalError>> DescribePortalAsResult(DescribePortalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribePortalError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribePortalRequest` | `src/AmazonIotSitewise/Requests/Portals/DescribePortalRequest.cs` |
| `DescribePortalResponse` | `src/AmazonIotSitewise/Models/DescribePortalResponse.cs` |
| `DescribePortalError` | `src/AmazonIotSitewise/Errors/DescribePortalError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### ListPortals

- **Auth**: `options.Sigv4`
- **Signature**: `ListPortals(ListPortalsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListPortalsResponse`
- **Result**: `Task<ApiResult<ListPortalsResponse, ListPortalsError>> ListPortalsAsResult(ListPortalsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListPortalsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPortalsRequest` | `src/AmazonIotSitewise/Requests/Portals/ListPortalsRequest.cs` |
| `ListPortalsResponse` | `src/AmazonIotSitewise/Models/ListPortalsResponse.cs` |
| `ListPortalsError` | `src/AmazonIotSitewise/Errors/ListPortalsError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### UpdatePortal

- **Auth**: `options.Sigv4`
- **Signature**: `UpdatePortal(UpdatePortalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PortalId`
- **Returns**: `UpdatePortalResponse`
- **Result**: `Task<ApiResult<UpdatePortalResponse, UpdatePortalError>> UpdatePortalAsResult(UpdatePortalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdatePortalError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictingOperationException([NotNullWhen(true)] out ConflictingOperationException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdatePortalRequest` | `src/AmazonIotSitewise/Requests/Portals/UpdatePortalRequest.cs` |
| `PortalsRequestUpdatePortal` | `src/AmazonIotSitewise/Models/PortalsRequestUpdatePortal.cs` |
| `UpdatePortalResponse` | `src/AmazonIotSitewise/Models/UpdatePortalResponse.cs` |
| `UpdatePortalError` | `src/AmazonIotSitewise/Errors/UpdatePortalError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ConflictingOperationException` | `src/AmazonIotSitewise/Models/ConflictingOperationException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

