<!-- Generated file — do not edit; regenerated with the SDK. -->

# Queries — operations

Accessor: `client.Queries` · Source: `src/AmazonIotSitewise/Api/Queries.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DescribeQuery

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeQuery(DescribeQueryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceName`, `QueryId`
- **Returns**: `DescribeQueryResponse`
- **Result**: `Task<ApiResult<DescribeQueryResponse, DescribeQueryError>> DescribeQueryAsResult(DescribeQueryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeQueryError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeQueryRequest` | `src/AmazonIotSitewise/Requests/Queries/DescribeQueryRequest.cs` |
| `DescribeQueryResponse` | `src/AmazonIotSitewise/Models/DescribeQueryResponse.cs` |
| `DescribeQueryError` | `src/AmazonIotSitewise/Errors/DescribeQueryError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonIotSitewise/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### ExecuteQuery

- **Auth**: `options.Sigv4`
- **Signature**: `ExecuteQuery(ExecuteQueryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ExecuteQueryResponse`
- **Result**: `Task<ApiResult<ExecuteQueryResponse, ExecuteQueryError>> ExecuteQueryAsResult(ExecuteQueryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ExecuteQueryError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ExecuteQueryRequest` | `src/AmazonIotSitewise/Requests/Queries/ExecuteQueryRequest.cs` |
| `QueriesExecutionRequest` | `src/AmazonIotSitewise/Models/QueriesExecutionRequest.cs` |
| `ExecuteQueryResponse` | `src/AmazonIotSitewise/Models/ExecuteQueryResponse.cs` |
| `ExecuteQueryError` | `src/AmazonIotSitewise/Errors/ExecuteQueryError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonIotSitewise/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotSitewise/Models/ServiceUnavailableException.cs` |

### ListQueries

- **Auth**: `options.Sigv4`
- **Signature**: `ListQueries(ListQueriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceName`
- **Query params (wire ← C#)**: `filter` ← `Filter`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListQueriesResponse`
- **Result**: `Task<ApiResult<ListQueriesResponse, ListQueriesError>> ListQueriesAsResult(ListQueriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListQueriesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListQueriesRequest` | `src/AmazonIotSitewise/Requests/Queries/ListQueriesRequest.cs` |
| `ListQueriesResponse` | `src/AmazonIotSitewise/Models/ListQueriesResponse.cs` |
| `ListQueriesError` | `src/AmazonIotSitewise/Errors/ListQueriesError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonIotSitewise/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### StartQuery

- **Auth**: `options.Sigv4`
- **Signature**: `StartQuery(StartQueryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceName`
- **Returns**: `StartQueryResponse`
- **Result**: `Task<ApiResult<StartQueryResponse, StartQueryError>> StartQueryAsResult(StartQueryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartQueryError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictingOperationException([NotNullWhen(true)] out ConflictingOperationException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartQueryRequest` | `src/AmazonIotSitewise/Requests/Queries/StartQueryRequest.cs` |
| `WorkspacesQueriesRequest` | `src/AmazonIotSitewise/Models/WorkspacesQueriesRequest.cs` |
| `StartQueryResponse` | `src/AmazonIotSitewise/Models/StartQueryResponse.cs` |
| `StartQueryError` | `src/AmazonIotSitewise/Errors/StartQueryError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonIotSitewise/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ConflictingOperationException` | `src/AmazonIotSitewise/Models/ConflictingOperationException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

