<!-- Generated file — do not edit; regenerated with the SDK. -->

# Actions — operations

Accessor: `client.Actions` · Source: `src/AmazonIotSitewise/Api/Actions.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DescribeAction

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeAction(DescribeActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ActionId`
- **Returns**: `DescribeActionResponse`
- **Result**: `Task<ApiResult<DescribeActionResponse, DescribeActionError>> DescribeActionAsResult(DescribeActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeActionError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeActionRequest` | `src/AmazonIotSitewise/Requests/Actions/DescribeActionRequest.cs` |
| `DescribeActionResponse` | `src/AmazonIotSitewise/Models/DescribeActionResponse.cs` |
| `DescribeActionError` | `src/AmazonIotSitewise/Errors/DescribeActionError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### ExecuteAction

- **Auth**: `options.Sigv4`
- **Signature**: `ExecuteAction(ExecuteActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ExecuteActionResponse`
- **Result**: `Task<ApiResult<ExecuteActionResponse, ExecuteActionError>> ExecuteActionAsResult(ExecuteActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ExecuteActionError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictingOperationException([NotNullWhen(true)] out ConflictingOperationException? value)` [409] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [410] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ExecuteActionRequest` | `src/AmazonIotSitewise/Requests/Actions/ExecuteActionRequest.cs` |
| `ActionsRequest` | `src/AmazonIotSitewise/Models/ActionsRequest.cs` |
| `ExecuteActionResponse` | `src/AmazonIotSitewise/Models/ExecuteActionResponse.cs` |
| `ExecuteActionError` | `src/AmazonIotSitewise/Errors/ExecuteActionError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ConflictingOperationException` | `src/AmazonIotSitewise/Models/ConflictingOperationException.cs` |
| `LimitExceededException` | `src/AmazonIotSitewise/Models/LimitExceededException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### ListActions

- **Auth**: `options.Sigv4`
- **Signature**: `ListActions(ListActionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TargetResourceType`, `TargetResourceId`
- **Query params (wire ← C#)**: `targetResourceType` ← `TargetResourceType`, `targetResourceId` ← `TargetResourceId`, `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`, `resolveToResourceType` ← `ResolveToResourceType`, `resolveToResourceId` ← `ResolveToResourceId`
- **Returns**: `ListActionsResponse`
- **Result**: `Task<ApiResult<ListActionsResponse, ListActionsError>> ListActionsAsResult(ListActionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListActionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListActionsRequest` | `src/AmazonIotSitewise/Requests/Actions/ListActionsRequest.cs` |
| `TargetResourceType` | `src/AmazonIotSitewise/Models/Enums/TargetResourceType.cs` |
| `ResolveToResourceType` | `src/AmazonIotSitewise/Models/Enums/ResolveToResourceType.cs` |
| `ListActionsResponse` | `src/AmazonIotSitewise/Models/ListActionsResponse.cs` |
| `ListActionsError` | `src/AmazonIotSitewise/Errors/ListActionsError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

