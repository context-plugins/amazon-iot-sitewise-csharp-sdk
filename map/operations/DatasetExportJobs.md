<!-- Generated file — do not edit; regenerated with the SDK. -->

# DatasetExportJobs — operations

Accessor: `client.DatasetExportJobs` · Source: `src/AmazonIotSitewise/Api/DatasetExportJobs.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateDatasetExportJob

- **Auth**: `options.Sigv4`
- **Signature**: `CreateDatasetExportJob(CreateDatasetExportJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceName`
- **Returns**: `CreateDatasetExportJobResponse`
- **Result**: `Task<ApiResult<CreateDatasetExportJobResponse, CreateDatasetExportJobError>> CreateDatasetExportJobAsResult(CreateDatasetExportJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateDatasetExportJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictingOperationException([NotNullWhen(true)] out ConflictingOperationException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateDatasetExportJobRequest` | `src/AmazonIotSitewise/Requests/DatasetExportJobs/CreateDatasetExportJobRequest.cs` |
| `WorkspacesDatasetExportJobsRequest` | `src/AmazonIotSitewise/Models/WorkspacesDatasetExportJobsRequest.cs` |
| `CreateDatasetExportJobResponse` | `src/AmazonIotSitewise/Models/CreateDatasetExportJobResponse.cs` |
| `CreateDatasetExportJobError` | `src/AmazonIotSitewise/Errors/CreateDatasetExportJobError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonIotSitewise/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ConflictingOperationException` | `src/AmazonIotSitewise/Models/ConflictingOperationException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### DescribeDatasetExportJob

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeDatasetExportJob(DescribeDatasetExportJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceName`, `JobId`
- **Returns**: `DescribeDatasetExportJobResponse`
- **Result**: `Task<ApiResult<DescribeDatasetExportJobResponse, DescribeDatasetExportJobError>> DescribeDatasetExportJobAsResult(DescribeDatasetExportJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeDatasetExportJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeDatasetExportJobRequest` | `src/AmazonIotSitewise/Requests/DatasetExportJobs/DescribeDatasetExportJobRequest.cs` |
| `DescribeDatasetExportJobResponse` | `src/AmazonIotSitewise/Models/DescribeDatasetExportJobResponse.cs` |
| `DescribeDatasetExportJobError` | `src/AmazonIotSitewise/Errors/DescribeDatasetExportJobError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonIotSitewise/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### ListDatasetExportJobs

- **Auth**: `options.Sigv4`
- **Signature**: `ListDatasetExportJobs(ListDatasetExportJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceName`
- **Query params (wire ← C#)**: `filter` ← `Filter`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListDatasetExportJobsResponse`
- **Result**: `Task<ApiResult<ListDatasetExportJobsResponse, ListDatasetExportJobsError>> ListDatasetExportJobsAsResult(ListDatasetExportJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListDatasetExportJobsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDatasetExportJobsRequest` | `src/AmazonIotSitewise/Requests/DatasetExportJobs/ListDatasetExportJobsRequest.cs` |
| `FilterAwsIoTSiteWiseDatasetExportJobsApi` | `src/AmazonIotSitewise/Models/Enums/FilterAwsIoTSiteWiseDatasetExportJobsApi.cs` |
| `ListDatasetExportJobsResponse` | `src/AmazonIotSitewise/Models/ListDatasetExportJobsResponse.cs` |
| `ListDatasetExportJobsError` | `src/AmazonIotSitewise/Errors/ListDatasetExportJobsError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonIotSitewise/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

