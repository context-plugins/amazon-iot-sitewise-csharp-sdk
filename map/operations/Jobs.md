<!-- Generated file — do not edit; regenerated with the SDK. -->

# Jobs — operations

Accessor: `client.Jobs` · Source: `src/AmazonIotSitewise/Api/Jobs.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateBulkImportJob

- **Auth**: `options.Sigv4`
- **Signature**: `CreateBulkImportJob(CreateBulkImportJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateBulkImportJobResponse`
- **Result**: `Task<ApiResult<CreateBulkImportJobResponse, CreateBulkImportJobError>> CreateBulkImportJobAsResult(CreateBulkImportJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateBulkImportJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictingOperationException([NotNullWhen(true)] out ConflictingOperationException? value)` [409] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [410] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateBulkImportJobRequest` | `src/AmazonIotSitewise/Requests/Jobs/CreateBulkImportJobRequest.cs` |
| `JobsRequest` | `src/AmazonIotSitewise/Models/JobsRequest.cs` |
| `CreateBulkImportJobResponse` | `src/AmazonIotSitewise/Models/CreateBulkImportJobResponse.cs` |
| `CreateBulkImportJobError` | `src/AmazonIotSitewise/Errors/CreateBulkImportJobError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ConflictingOperationException` | `src/AmazonIotSitewise/Models/ConflictingOperationException.cs` |
| `LimitExceededException` | `src/AmazonIotSitewise/Models/LimitExceededException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### DescribeBulkImportJob

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeBulkImportJob(DescribeBulkImportJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `JobId`
- **Query params (wire ← C#)**: `workspaceName` ← `WorkspaceName`
- **Returns**: `DescribeBulkImportJobResponse`
- **Result**: `Task<ApiResult<DescribeBulkImportJobResponse, DescribeBulkImportJobError>> DescribeBulkImportJobAsResult(DescribeBulkImportJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeBulkImportJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeBulkImportJobRequest` | `src/AmazonIotSitewise/Requests/Jobs/DescribeBulkImportJobRequest.cs` |
| `DescribeBulkImportJobResponse` | `src/AmazonIotSitewise/Models/DescribeBulkImportJobResponse.cs` |
| `DescribeBulkImportJobError` | `src/AmazonIotSitewise/Errors/DescribeBulkImportJobError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### ListBulkImportJobs

- **Auth**: `options.Sigv4`
- **Signature**: `ListBulkImportJobs(ListBulkImportJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`, `filter` ← `Filter`, `workspaceName` ← `WorkspaceName`
- **Returns**: `ListBulkImportJobsResponse`
- **Result**: `Task<ApiResult<ListBulkImportJobsResponse, ListBulkImportJobsError>> ListBulkImportJobsAsResult(ListBulkImportJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListBulkImportJobsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListBulkImportJobsRequest` | `src/AmazonIotSitewise/Requests/Jobs/ListBulkImportJobsRequest.cs` |
| `FilterAwsIoTSiteWiseJobsApi` | `src/AmazonIotSitewise/Models/Enums/FilterAwsIoTSiteWiseJobsApi.cs` |
| `ListBulkImportJobsResponse` | `src/AmazonIotSitewise/Models/ListBulkImportJobsResponse.cs` |
| `ListBulkImportJobsError` | `src/AmazonIotSitewise/Errors/ListBulkImportJobsError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

