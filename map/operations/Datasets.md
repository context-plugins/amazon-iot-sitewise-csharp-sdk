<!-- Generated file — do not edit; regenerated with the SDK. -->

# Datasets — operations

Accessor: `client.Datasets` · Source: `src/AmazonIotSitewise/Api/Datasets.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateDataset

- **Auth**: `options.Sigv4`
- **Signature**: `CreateDataset(CreateDatasetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateDatasetResponse`
- **Result**: `Task<ApiResult<CreateDatasetResponse, CreateDatasetError>> CreateDatasetAsResult(CreateDatasetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateDatasetError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictingOperationException([NotNullWhen(true)] out ConflictingOperationException? value)` [409] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [410] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateDatasetRequest` | `src/AmazonIotSitewise/Requests/Datasets/CreateDatasetRequest.cs` |
| `DatasetsRequest` | `src/AmazonIotSitewise/Models/DatasetsRequest.cs` |
| `CreateDatasetResponse` | `src/AmazonIotSitewise/Models/CreateDatasetResponse.cs` |
| `CreateDatasetError` | `src/AmazonIotSitewise/Errors/CreateDatasetError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ConflictingOperationException` | `src/AmazonIotSitewise/Models/ConflictingOperationException.cs` |
| `LimitExceededException` | `src/AmazonIotSitewise/Models/LimitExceededException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### DeleteDataset

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteDataset(DeleteDatasetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DatasetId`
- **Query params (wire ← C#)**: `workspaceName` ← `WorkspaceName`, `clientToken` ← `ClientToken`
- **Returns**: `DeleteDatasetResponse`
- **Result**: `Task<ApiResult<DeleteDatasetResponse, DeleteDatasetError>> DeleteDatasetAsResult(DeleteDatasetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteDatasetError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictingOperationException([NotNullWhen(true)] out ConflictingOperationException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteDatasetRequest` | `src/AmazonIotSitewise/Requests/Datasets/DeleteDatasetRequest.cs` |
| `DeleteDatasetResponse` | `src/AmazonIotSitewise/Models/DeleteDatasetResponse.cs` |
| `DeleteDatasetError` | `src/AmazonIotSitewise/Errors/DeleteDatasetError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ConflictingOperationException` | `src/AmazonIotSitewise/Models/ConflictingOperationException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### DescribeDataset

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeDataset(DescribeDatasetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DatasetId`
- **Query params (wire ← C#)**: `workspaceName` ← `WorkspaceName`, `datasetVersion` ← `DatasetVersion`
- **Returns**: `DescribeDatasetResponse`
- **Result**: `Task<ApiResult<DescribeDatasetResponse, DescribeDatasetError>> DescribeDatasetAsResult(DescribeDatasetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeDatasetError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeDatasetRequest` | `src/AmazonIotSitewise/Requests/Datasets/DescribeDatasetRequest.cs` |
| `DescribeDatasetResponse` | `src/AmazonIotSitewise/Models/DescribeDatasetResponse.cs` |
| `DescribeDatasetError` | `src/AmazonIotSitewise/Errors/DescribeDatasetError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### ListDatasets

- **Auth**: `options.Sigv4`
- **Signature**: `ListDatasets(ListDatasetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SourceType`
- **Query params (wire ← C#)**: `sourceType` ← `SourceType`, `workspaceName` ← `WorkspaceName`, `datasetType` ← `DatasetType`, `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListDatasetsResponse`
- **Result**: `Task<ApiResult<ListDatasetsResponse, ListDatasetsError>> ListDatasetsAsResult(ListDatasetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListDatasetsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDatasetsRequest` | `src/AmazonIotSitewise/Requests/Datasets/ListDatasetsRequest.cs` |
| `SourceTypeListDatasets` | `src/AmazonIotSitewise/Models/Enums/SourceTypeListDatasets.cs` |
| `DatasetTypeListDatasets` | `src/AmazonIotSitewise/Models/Enums/DatasetTypeListDatasets.cs` |
| `ListDatasetsResponse` | `src/AmazonIotSitewise/Models/ListDatasetsResponse.cs` |
| `ListDatasetsError` | `src/AmazonIotSitewise/Errors/ListDatasetsError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### UpdateDataset

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateDataset(UpdateDatasetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DatasetId`
- **Returns**: `UpdateDatasetResponse`
- **Result**: `Task<ApiResult<UpdateDatasetResponse, UpdateDatasetError>> UpdateDatasetAsResult(UpdateDatasetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateDatasetError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictingOperationException([NotNullWhen(true)] out ConflictingOperationException? value)` [409] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [410] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateDatasetRequest` | `src/AmazonIotSitewise/Requests/Datasets/UpdateDatasetRequest.cs` |
| `DatasetsRequestUpdateDataset` | `src/AmazonIotSitewise/Models/DatasetsRequestUpdateDataset.cs` |
| `UpdateDatasetResponse` | `src/AmazonIotSitewise/Models/UpdateDatasetResponse.cs` |
| `UpdateDatasetError` | `src/AmazonIotSitewise/Errors/UpdateDatasetError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ConflictingOperationException` | `src/AmazonIotSitewise/Models/ConflictingOperationException.cs` |
| `LimitExceededException` | `src/AmazonIotSitewise/Models/LimitExceededException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

