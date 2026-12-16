<!-- Generated file — do not edit; regenerated with the SDK. -->

# Pipelines — operations

Accessor: `client.Pipelines` · Source: `src/AmazonIotSitewise/Api/Pipelines.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreatePipeline

- **Auth**: `options.Sigv4`
- **Signature**: `CreatePipeline(CreatePipelineRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceName`
- **Returns**: `CreatePipelineResponse`
- **Result**: `Task<ApiResult<CreatePipelineResponse, CreatePipelineError>> CreatePipelineAsResult(CreatePipelineRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreatePipelineError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictingOperationException([NotNullWhen(true)] out ConflictingOperationException? value)` [409] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [410] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreatePipelineRequest` | `src/AmazonIotSitewise/Requests/Pipelines/CreatePipelineRequest.cs` |
| `WorkspacesPipelinesRequest` | `src/AmazonIotSitewise/Models/WorkspacesPipelinesRequest.cs` |
| `CreatePipelineResponse` | `src/AmazonIotSitewise/Models/CreatePipelineResponse.cs` |
| `CreatePipelineError` | `src/AmazonIotSitewise/Errors/CreatePipelineError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonIotSitewise/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ConflictingOperationException` | `src/AmazonIotSitewise/Models/ConflictingOperationException.cs` |
| `LimitExceededException` | `src/AmazonIotSitewise/Models/LimitExceededException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### DeletePipeline

- **Auth**: `options.Sigv4`
- **Signature**: `DeletePipeline(DeletePipelineRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceName`, `PipelineName`
- **Returns**: `DeletePipelineResponse`
- **Result**: `Task<ApiResult<DeletePipelineResponse, DeletePipelineError>> DeletePipelineAsResult(DeletePipelineRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeletePipelineError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictingOperationException([NotNullWhen(true)] out ConflictingOperationException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeletePipelineRequest` | `src/AmazonIotSitewise/Requests/Pipelines/DeletePipelineRequest.cs` |
| `DeletePipelineResponse` | `src/AmazonIotSitewise/Models/DeletePipelineResponse.cs` |
| `DeletePipelineError` | `src/AmazonIotSitewise/Errors/DeletePipelineError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonIotSitewise/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ConflictingOperationException` | `src/AmazonIotSitewise/Models/ConflictingOperationException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### DescribePipeline

- **Auth**: `options.Sigv4`
- **Signature**: `DescribePipeline(DescribePipelineRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceName`, `PipelineName`
- **Query params (wire ← C#)**: `version` ← `Version`
- **Returns**: `DescribePipelineResponse`
- **Result**: `Task<ApiResult<DescribePipelineResponse, DescribePipelineError>> DescribePipelineAsResult(DescribePipelineRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribePipelineError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribePipelineRequest` | `src/AmazonIotSitewise/Requests/Pipelines/DescribePipelineRequest.cs` |
| `DescribePipelineResponse` | `src/AmazonIotSitewise/Models/DescribePipelineResponse.cs` |
| `DescribePipelineError` | `src/AmazonIotSitewise/Errors/DescribePipelineError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonIotSitewise/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### ListPipelines

- **Auth**: `options.Sigv4`
- **Signature**: `ListPipelines(ListPipelinesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceName`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListPipelinesResponse`
- **Result**: `Task<ApiResult<ListPipelinesResponse, ListPipelinesError>> ListPipelinesAsResult(ListPipelinesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListPipelinesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPipelinesRequest` | `src/AmazonIotSitewise/Requests/Pipelines/ListPipelinesRequest.cs` |
| `ListPipelinesResponse` | `src/AmazonIotSitewise/Models/ListPipelinesResponse.cs` |
| `ListPipelinesError` | `src/AmazonIotSitewise/Errors/ListPipelinesError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonIotSitewise/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### UpdatePipeline

- **Auth**: `options.Sigv4`
- **Signature**: `UpdatePipeline(UpdatePipelineRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceName`, `PipelineName`
- **Returns**: `UpdatePipelineResponse`
- **Result**: `Task<ApiResult<UpdatePipelineResponse, UpdatePipelineError>> UpdatePipelineAsResult(UpdatePipelineRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdatePipelineError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictingOperationException([NotNullWhen(true)] out ConflictingOperationException? value)` [409] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [410] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdatePipelineRequest` | `src/AmazonIotSitewise/Requests/Pipelines/UpdatePipelineRequest.cs` |
| `WorkspacesPipelinesRequestUpdatePipeline` | `src/AmazonIotSitewise/Models/WorkspacesPipelinesRequestUpdatePipeline.cs` |
| `UpdatePipelineResponse` | `src/AmazonIotSitewise/Models/UpdatePipelineResponse.cs` |
| `UpdatePipelineError` | `src/AmazonIotSitewise/Errors/UpdatePipelineError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonIotSitewise/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ConflictingOperationException` | `src/AmazonIotSitewise/Models/ConflictingOperationException.cs` |
| `LimitExceededException` | `src/AmazonIotSitewise/Models/LimitExceededException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

