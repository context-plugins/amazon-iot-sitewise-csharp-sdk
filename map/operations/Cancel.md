<!-- Generated file — do not edit; regenerated with the SDK. -->

# Cancel — operations

Accessor: `client.Cancel` · Source: `src/AmazonIotSitewise/Api/Cancel.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CancelEnrichmentJob

- **Auth**: `options.Sigv4`
- **Signature**: `CancelEnrichmentJob(CancelEnrichmentJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceName`, `JobId`
- **Returns**: `CancelEnrichmentJobResponse`
- **Result**: `Task<ApiResult<CancelEnrichmentJobResponse, CancelEnrichmentJobError>> CancelEnrichmentJobAsResult(CancelEnrichmentJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CancelEnrichmentJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictingOperationException([NotNullWhen(true)] out ConflictingOperationException? value)` [409] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [410] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CancelEnrichmentJobRequest` | `src/AmazonIotSitewise/Requests/Cancel/CancelEnrichmentJobRequest.cs` |
| `CancelEnrichmentJobResponse` | `src/AmazonIotSitewise/Models/CancelEnrichmentJobResponse.cs` |
| `CancelEnrichmentJobError` | `src/AmazonIotSitewise/Errors/CancelEnrichmentJobError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonIotSitewise/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ConflictingOperationException` | `src/AmazonIotSitewise/Models/ConflictingOperationException.cs` |
| `LimitExceededException` | `src/AmazonIotSitewise/Models/LimitExceededException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### CancelPipelineExecution

- **Auth**: `options.Sigv4`
- **Signature**: `CancelPipelineExecution(CancelPipelineExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceName`, `PipelineName`, `PipelineExecutionId`
- **Returns**: `CancelPipelineExecutionResponse`
- **Result**: `Task<ApiResult<CancelPipelineExecutionResponse, CancelPipelineExecutionError>> CancelPipelineExecutionAsResult(CancelPipelineExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CancelPipelineExecutionError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictingOperationException([NotNullWhen(true)] out ConflictingOperationException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CancelPipelineExecutionRequest` | `src/AmazonIotSitewise/Requests/Cancel/CancelPipelineExecutionRequest.cs` |
| `WorkspacesPipelinesExecutionsPipelineExecutionIdCancelRequest` | `src/AmazonIotSitewise/Models/WorkspacesPipelinesExecutionsPipelineExecutionIdCancelRequest.cs` |
| `CancelPipelineExecutionResponse` | `src/AmazonIotSitewise/Models/CancelPipelineExecutionResponse.cs` |
| `CancelPipelineExecutionError` | `src/AmazonIotSitewise/Errors/CancelPipelineExecutionError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonIotSitewise/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ConflictingOperationException` | `src/AmazonIotSitewise/Models/ConflictingOperationException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### CancelQuery

- **Auth**: `options.Sigv4`
- **Signature**: `CancelQuery(CancelQueryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceName`, `QueryId`
- **Returns**: `CancelQueryResponse`
- **Result**: `Task<ApiResult<CancelQueryResponse, CancelQueryError>> CancelQueryAsResult(CancelQueryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CancelQueryError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictingOperationException([NotNullWhen(true)] out ConflictingOperationException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CancelQueryRequest` | `src/AmazonIotSitewise/Requests/Cancel/CancelQueryRequest.cs` |
| `CancelQueryResponse` | `src/AmazonIotSitewise/Models/CancelQueryResponse.cs` |
| `CancelQueryError` | `src/AmazonIotSitewise/Errors/CancelQueryError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonIotSitewise/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ConflictingOperationException` | `src/AmazonIotSitewise/Models/ConflictingOperationException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

