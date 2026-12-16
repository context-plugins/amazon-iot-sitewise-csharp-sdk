<!-- Generated file — do not edit; regenerated with the SDK. -->

# Workspaces — operations

Accessor: `client.Workspaces` · Source: `src/AmazonIotSitewise/Api/Workspaces.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateWorkspace

- **Auth**: `options.Sigv4`
- **Signature**: `CreateWorkspace(CreateWorkspaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateWorkspaceResponse`
- **Result**: `Task<ApiResult<CreateWorkspaceResponse, CreateWorkspaceError>> CreateWorkspaceAsResult(CreateWorkspaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateWorkspaceError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetConflictingOperationException([NotNullWhen(true)] out ConflictingOperationException? value)` [409] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [410] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateWorkspaceRequest` | `src/AmazonIotSitewise/Requests/Workspaces/CreateWorkspaceRequest.cs` |
| `WorkspacesRequest` | `src/AmazonIotSitewise/Models/WorkspacesRequest.cs` |
| `CreateWorkspaceResponse` | `src/AmazonIotSitewise/Models/CreateWorkspaceResponse.cs` |
| `CreateWorkspaceError` | `src/AmazonIotSitewise/Errors/CreateWorkspaceError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonIotSitewise/Models/AccessDeniedException.cs` |
| `ConflictingOperationException` | `src/AmazonIotSitewise/Models/ConflictingOperationException.cs` |
| `LimitExceededException` | `src/AmazonIotSitewise/Models/LimitExceededException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### DeleteWorkspace

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteWorkspace(DeleteWorkspaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceName`
- **Query params (wire ← C#)**: `clientToken` ← `ClientToken`
- **Returns**: `DeleteWorkspaceResponse`
- **Result**: `Task<ApiResult<DeleteWorkspaceResponse, DeleteWorkspaceError>> DeleteWorkspaceAsResult(DeleteWorkspaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteWorkspaceError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictingOperationException([NotNullWhen(true)] out ConflictingOperationException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteWorkspaceRequest` | `src/AmazonIotSitewise/Requests/Workspaces/DeleteWorkspaceRequest.cs` |
| `DeleteWorkspaceResponse` | `src/AmazonIotSitewise/Models/DeleteWorkspaceResponse.cs` |
| `DeleteWorkspaceError` | `src/AmazonIotSitewise/Errors/DeleteWorkspaceError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonIotSitewise/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ConflictingOperationException` | `src/AmazonIotSitewise/Models/ConflictingOperationException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### DescribeWorkspace

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeWorkspace(DescribeWorkspaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceName`
- **Returns**: `DescribeWorkspaceResponse`
- **Result**: `Task<ApiResult<DescribeWorkspaceResponse, DescribeWorkspaceError>> DescribeWorkspaceAsResult(DescribeWorkspaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeWorkspaceError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeWorkspaceRequest` | `src/AmazonIotSitewise/Requests/Workspaces/DescribeWorkspaceRequest.cs` |
| `DescribeWorkspaceResponse` | `src/AmazonIotSitewise/Models/DescribeWorkspaceResponse.cs` |
| `DescribeWorkspaceError` | `src/AmazonIotSitewise/Errors/DescribeWorkspaceError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonIotSitewise/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### ListWorkspaces

- **Auth**: `options.Sigv4`
- **Signature**: `ListWorkspaces(ListWorkspacesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListWorkspacesResponse`
- **Result**: `Task<ApiResult<ListWorkspacesResponse, ListWorkspacesError>> ListWorkspacesAsResult(ListWorkspacesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListWorkspacesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListWorkspacesRequest` | `src/AmazonIotSitewise/Requests/Workspaces/ListWorkspacesRequest.cs` |
| `ListWorkspacesResponse` | `src/AmazonIotSitewise/Models/ListWorkspacesResponse.cs` |
| `ListWorkspacesError` | `src/AmazonIotSitewise/Errors/ListWorkspacesError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonIotSitewise/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### UpdateWorkspace

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateWorkspace(UpdateWorkspaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceName`
- **Returns**: `UpdateWorkspaceResponse`
- **Result**: `Task<ApiResult<UpdateWorkspaceResponse, UpdateWorkspaceError>> UpdateWorkspaceAsResult(UpdateWorkspaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateWorkspaceError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictingOperationException([NotNullWhen(true)] out ConflictingOperationException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateWorkspaceRequest` | `src/AmazonIotSitewise/Requests/Workspaces/UpdateWorkspaceRequest.cs` |
| `WorkspacesRequestUpdateWorkspace` | `src/AmazonIotSitewise/Models/WorkspacesRequestUpdateWorkspace.cs` |
| `UpdateWorkspaceResponse` | `src/AmazonIotSitewise/Models/UpdateWorkspaceResponse.cs` |
| `UpdateWorkspaceError` | `src/AmazonIotSitewise/Errors/UpdateWorkspaceError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonIotSitewise/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ConflictingOperationException` | `src/AmazonIotSitewise/Models/ConflictingOperationException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

