<!-- Generated file — do not edit; regenerated with the SDK. -->

# Executions — operations

Accessor: `client.Executions` · Source: `src/AmazonIotSitewise/Api/Executions.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DescribeExecution

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeExecution(DescribeExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ExecutionId`
- **Returns**: `DescribeExecutionResponse`
- **Result**: `Task<ApiResult<DescribeExecutionResponse, DescribeExecutionError>> DescribeExecutionAsResult(DescribeExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeExecutionError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeExecutionRequest` | `src/AmazonIotSitewise/Requests/Executions/DescribeExecutionRequest.cs` |
| `DescribeExecutionResponse` | `src/AmazonIotSitewise/Models/DescribeExecutionResponse.cs` |
| `DescribeExecutionError` | `src/AmazonIotSitewise/Errors/DescribeExecutionError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### DescribePipelineExecution

- **Auth**: `options.Sigv4`
- **Signature**: `DescribePipelineExecution(DescribePipelineExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceName`, `PipelineName`, `PipelineExecutionId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `DescribePipelineExecutionResponse`
- **Result**: `Task<ApiResult<DescribePipelineExecutionResponse, DescribePipelineExecutionError>> DescribePipelineExecutionAsResult(DescribePipelineExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribePipelineExecutionError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribePipelineExecutionRequest` | `src/AmazonIotSitewise/Requests/Executions/DescribePipelineExecutionRequest.cs` |
| `DescribePipelineExecutionResponse` | `src/AmazonIotSitewise/Models/DescribePipelineExecutionResponse.cs` |
| `DescribePipelineExecutionError` | `src/AmazonIotSitewise/Errors/DescribePipelineExecutionError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonIotSitewise/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### ListExecutions

- **Auth**: `options.Sigv4`
- **Signature**: `ListExecutions(ListExecutionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TargetResourceType`, `TargetResourceId`
- **Query params (wire ← C#)**: `targetResourceType` ← `TargetResourceType`, `targetResourceId` ← `TargetResourceId`, `resolveToResourceType` ← `ResolveToResourceType`, `resolveToResourceId` ← `ResolveToResourceId`, `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`, `actionType` ← `ActionType`
- **Returns**: `ListExecutionsResponse`
- **Result**: `Task<ApiResult<ListExecutionsResponse, ListExecutionsError>> ListExecutionsAsResult(ListExecutionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListExecutionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListExecutionsRequest` | `src/AmazonIotSitewise/Requests/Executions/ListExecutionsRequest.cs` |
| `TargetResourceType` | `src/AmazonIotSitewise/Models/Enums/TargetResourceType.cs` |
| `ResolveToResourceType` | `src/AmazonIotSitewise/Models/Enums/ResolveToResourceType.cs` |
| `ListExecutionsResponse` | `src/AmazonIotSitewise/Models/ListExecutionsResponse.cs` |
| `ListExecutionsError` | `src/AmazonIotSitewise/Errors/ListExecutionsError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### ListPipelineExecutions

- **Auth**: `options.Sigv4`
- **Signature**: `ListPipelineExecutions(ListPipelineExecutionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceName`, `PipelineName`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`, `state` ← `State`, `startTimeAfter` ← `StartTimeAfter`, `startTimeBefore` ← `StartTimeBefore`, `endTimeAfter` ← `EndTimeAfter`, `endTimeBefore` ← `EndTimeBefore`
- **Returns**: `ListPipelineExecutionsResponse`
- **Result**: `Task<ApiResult<ListPipelineExecutionsResponse, ListPipelineExecutionsError>> ListPipelineExecutionsAsResult(ListPipelineExecutionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListPipelineExecutionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPipelineExecutionsRequest` | `src/AmazonIotSitewise/Requests/Executions/ListPipelineExecutionsRequest.cs` |
| `StateListPipelineExecutions` | `src/AmazonIotSitewise/Models/Enums/StateListPipelineExecutions.cs` |
| `ListPipelineExecutionsResponse` | `src/AmazonIotSitewise/Models/ListPipelineExecutionsResponse.cs` |
| `ListPipelineExecutionsError` | `src/AmazonIotSitewise/Errors/ListPipelineExecutionsError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonIotSitewise/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### StartPipelineExecution

- **Auth**: `options.Sigv4`
- **Signature**: `StartPipelineExecution(StartPipelineExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceName`, `PipelineName`
- **Returns**: `StartPipelineExecutionResponse`
- **Result**: `Task<ApiResult<StartPipelineExecutionResponse, StartPipelineExecutionError>> StartPipelineExecutionAsResult(StartPipelineExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartPipelineExecutionError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictingOperationException([NotNullWhen(true)] out ConflictingOperationException? value)` [409] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [410] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartPipelineExecutionRequest` | `src/AmazonIotSitewise/Requests/Executions/StartPipelineExecutionRequest.cs` |
| `WorkspacesPipelinesExecutionsRequest` | `src/AmazonIotSitewise/Models/WorkspacesPipelinesExecutionsRequest.cs` |
| `StartPipelineExecutionResponse` | `src/AmazonIotSitewise/Models/StartPipelineExecutionResponse.cs` |
| `StartPipelineExecutionError` | `src/AmazonIotSitewise/Errors/StartPipelineExecutionError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonIotSitewise/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ConflictingOperationException` | `src/AmazonIotSitewise/Models/ConflictingOperationException.cs` |
| `LimitExceededException` | `src/AmazonIotSitewise/Models/LimitExceededException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

