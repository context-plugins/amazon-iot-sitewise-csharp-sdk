<!-- Generated file — do not edit; regenerated with the SDK. -->

# Searches — operations

Accessor: `client.Searches` · Source: `src/AmazonIotSitewise/Api/Searches.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DescribeSearch

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeSearch(DescribeSearchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceName`, `SearchId`
- **Returns**: `DescribeSearchResponse`
- **Result**: `Task<ApiResult<DescribeSearchResponse, DescribeSearchError>> DescribeSearchAsResult(DescribeSearchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeSearchError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeSearchRequest` | `src/AmazonIotSitewise/Requests/Searches/DescribeSearchRequest.cs` |
| `DescribeSearchResponse` | `src/AmazonIotSitewise/Models/DescribeSearchResponse.cs` |
| `DescribeSearchError` | `src/AmazonIotSitewise/Errors/DescribeSearchError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonIotSitewise/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### ListSearches

- **Auth**: `options.Sigv4`
- **Signature**: `ListSearches(ListSearchesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceName`
- **Returns**: `ListSearchesResponse`
- **Result**: `Task<ApiResult<ListSearchesResponse, ListSearchesError>> ListSearchesAsResult(ListSearchesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListSearchesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSearchesRequest` | `src/AmazonIotSitewise/Requests/Searches/ListSearchesRequest.cs` |
| `WorkspacesSearchesListRequest` | `src/AmazonIotSitewise/Models/WorkspacesSearchesListRequest.cs` |
| `ListSearchesResponse` | `src/AmazonIotSitewise/Models/ListSearchesResponse.cs` |
| `ListSearchesError` | `src/AmazonIotSitewise/Errors/ListSearchesError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonIotSitewise/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### StartSearch

- **Auth**: `options.Sigv4`
- **Signature**: `StartSearch(StartSearchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceName`
- **Returns**: `StartSearchResponse`
- **Result**: `Task<ApiResult<StartSearchResponse, StartSearchError>> StartSearchAsResult(StartSearchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartSearchError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictingOperationException([NotNullWhen(true)] out ConflictingOperationException? value)` [409] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [410] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartSearchRequest` | `src/AmazonIotSitewise/Requests/Searches/StartSearchRequest.cs` |
| `WorkspacesSearchesRequest` | `src/AmazonIotSitewise/Models/WorkspacesSearchesRequest.cs` |
| `StartSearchResponse` | `src/AmazonIotSitewise/Models/StartSearchResponse.cs` |
| `StartSearchError` | `src/AmazonIotSitewise/Errors/StartSearchError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonIotSitewise/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ConflictingOperationException` | `src/AmazonIotSitewise/Models/ConflictingOperationException.cs` |
| `LimitExceededException` | `src/AmazonIotSitewise/Models/LimitExceededException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

