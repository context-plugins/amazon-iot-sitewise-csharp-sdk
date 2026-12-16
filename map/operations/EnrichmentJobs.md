<!-- Generated file — do not edit; regenerated with the SDK. -->

# EnrichmentJobs — operations

Accessor: `client.EnrichmentJobs` · Source: `src/AmazonIotSitewise/Api/EnrichmentJobs.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateEnrichmentJob

- **Auth**: `options.Sigv4`
- **Signature**: `CreateEnrichmentJob(CreateEnrichmentJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceName`
- **Returns**: `CreateEnrichmentJobResponse`
- **Result**: `Task<ApiResult<CreateEnrichmentJobResponse, CreateEnrichmentJobError>> CreateEnrichmentJobAsResult(CreateEnrichmentJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateEnrichmentJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictingOperationException([NotNullWhen(true)] out ConflictingOperationException? value)` [409] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [410] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateEnrichmentJobRequest` | `src/AmazonIotSitewise/Requests/EnrichmentJobs/CreateEnrichmentJobRequest.cs` |
| `WorkspacesEnrichmentJobsRequest` | `src/AmazonIotSitewise/Models/WorkspacesEnrichmentJobsRequest.cs` |
| `CreateEnrichmentJobResponse` | `src/AmazonIotSitewise/Models/CreateEnrichmentJobResponse.cs` |
| `CreateEnrichmentJobError` | `src/AmazonIotSitewise/Errors/CreateEnrichmentJobError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonIotSitewise/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ConflictingOperationException` | `src/AmazonIotSitewise/Models/ConflictingOperationException.cs` |
| `LimitExceededException` | `src/AmazonIotSitewise/Models/LimitExceededException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### DescribeEnrichmentJob

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeEnrichmentJob(DescribeEnrichmentJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceName`, `JobId`
- **Returns**: `DescribeEnrichmentJobResponse`
- **Result**: `Task<ApiResult<DescribeEnrichmentJobResponse, DescribeEnrichmentJobError>> DescribeEnrichmentJobAsResult(DescribeEnrichmentJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeEnrichmentJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictingOperationException([NotNullWhen(true)] out ConflictingOperationException? value)` [409] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [410] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeEnrichmentJobRequest` | `src/AmazonIotSitewise/Requests/EnrichmentJobs/DescribeEnrichmentJobRequest.cs` |
| `DescribeEnrichmentJobResponse` | `src/AmazonIotSitewise/Models/DescribeEnrichmentJobResponse.cs` |
| `DescribeEnrichmentJobError` | `src/AmazonIotSitewise/Errors/DescribeEnrichmentJobError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonIotSitewise/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ConflictingOperationException` | `src/AmazonIotSitewise/Models/ConflictingOperationException.cs` |
| `LimitExceededException` | `src/AmazonIotSitewise/Models/LimitExceededException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### ListEnrichmentJobs

- **Auth**: `options.Sigv4`
- **Signature**: `ListEnrichmentJobs(ListEnrichmentJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceName`
- **Query params (wire ← C#)**: `datasetId` ← `DatasetId`, `propertyAlias` ← `PropertyAlias`, `timeSeriesId` ← `TimeSeriesId`, `status` ← `Status`, `jobType` ← `JobType`, `startDate` ← `StartDate`, `endDate` ← `EndDate`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListEnrichmentJobsResponse`
- **Result**: `Task<ApiResult<ListEnrichmentJobsResponse, ListEnrichmentJobsError>> ListEnrichmentJobsAsResult(ListEnrichmentJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListEnrichmentJobsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictingOperationException([NotNullWhen(true)] out ConflictingOperationException? value)` [409] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [410] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListEnrichmentJobsRequest` | `src/AmazonIotSitewise/Requests/EnrichmentJobs/ListEnrichmentJobsRequest.cs` |
| `StatusListEnrichmentJobs` | `src/AmazonIotSitewise/Models/Enums/StatusListEnrichmentJobs.cs` |
| `JobType` | `src/AmazonIotSitewise/Models/Enums/JobType.cs` |
| `ListEnrichmentJobsResponse` | `src/AmazonIotSitewise/Models/ListEnrichmentJobsResponse.cs` |
| `ListEnrichmentJobsError` | `src/AmazonIotSitewise/Errors/ListEnrichmentJobsError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonIotSitewise/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ConflictingOperationException` | `src/AmazonIotSitewise/Models/ConflictingOperationException.cs` |
| `LimitExceededException` | `src/AmazonIotSitewise/Models/LimitExceededException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

