<!-- Generated file — do not edit; regenerated with the SDK. -->

# LoggingApi — operations

Accessor: `client.LoggingApi` · Source: `src/AmazonIotSitewise/Api/LoggingApi.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DescribeLoggingOptions

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeLoggingOptions(DescribeLoggingOptionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `workspaceName` ← `WorkspaceName`
- **Returns**: `DescribeLoggingOptionsResponse`
- **Result**: `Task<ApiResult<DescribeLoggingOptionsResponse, DescribeLoggingOptionsError>> DescribeLoggingOptionsAsResult(DescribeLoggingOptionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeLoggingOptionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeLoggingOptionsRequest` | `src/AmazonIotSitewise/Requests/LoggingApi/DescribeLoggingOptionsRequest.cs` |
| `DescribeLoggingOptionsResponse` | `src/AmazonIotSitewise/Models/DescribeLoggingOptionsResponse.cs` |
| `DescribeLoggingOptionsError` | `src/AmazonIotSitewise/Errors/DescribeLoggingOptionsError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### PutLoggingOptions

- **Auth**: `options.Sigv4`
- **Signature**: `PutLoggingOptions(PutLoggingOptionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, PutLoggingOptionsError>> PutLoggingOptionsAsResult(PutLoggingOptionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutLoggingOptionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictingOperationException([NotNullWhen(true)] out ConflictingOperationException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutLoggingOptionsRequest` | `src/AmazonIotSitewise/Requests/LoggingApi/PutLoggingOptionsRequest.cs` |
| `LoggingRequest` | `src/AmazonIotSitewise/Models/LoggingRequest.cs` |
| `PutLoggingOptionsError` | `src/AmazonIotSitewise/Errors/PutLoggingOptionsError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ConflictingOperationException` | `src/AmazonIotSitewise/Models/ConflictingOperationException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

