<!-- Generated file — do not edit; regenerated with the SDK. -->

# DataSegments — operations

Accessor: `client.DataSegments` · Source: `src/AmazonIotSitewise/Api/DataSegments.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### BatchAssociateDataSegmentsToDataset

- **Auth**: `options.Sigv4`
- **Signature**: `BatchAssociateDataSegmentsToDataset(BatchAssociateDataSegmentsToDatasetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DatasetId`
- **Returns**: `BatchAssociateDataSegmentsToDatasetResponse`
- **Result**: `Task<ApiResult<BatchAssociateDataSegmentsToDatasetResponse, BatchAssociateDataSegmentsToDatasetError>> BatchAssociateDataSegmentsToDatasetAsResult(BatchAssociateDataSegmentsToDatasetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchAssociateDataSegmentsToDatasetError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictingOperationException([NotNullWhen(true)] out ConflictingOperationException? value)` [409] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [410] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchAssociateDataSegmentsToDatasetRequest` | `src/AmazonIotSitewise/Requests/DataSegments/BatchAssociateDataSegmentsToDatasetRequest.cs` |
| `DatasetsDataSegmentsAssociateRequest` | `src/AmazonIotSitewise/Models/DatasetsDataSegmentsAssociateRequest.cs` |
| `BatchAssociateDataSegmentsToDatasetResponse` | `src/AmazonIotSitewise/Models/BatchAssociateDataSegmentsToDatasetResponse.cs` |
| `BatchAssociateDataSegmentsToDatasetError` | `src/AmazonIotSitewise/Errors/BatchAssociateDataSegmentsToDatasetError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ConflictingOperationException` | `src/AmazonIotSitewise/Models/ConflictingOperationException.cs` |
| `LimitExceededException` | `src/AmazonIotSitewise/Models/LimitExceededException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### BatchDeleteDatasetDataSegments

- **Auth**: `options.Sigv4`
- **Signature**: `BatchDeleteDatasetDataSegments(BatchDeleteDatasetDataSegmentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DatasetId`
- **Returns**: `BatchDeleteDatasetDataSegmentsResponse`
- **Result**: `Task<ApiResult<BatchDeleteDatasetDataSegmentsResponse, BatchDeleteDatasetDataSegmentsError>> BatchDeleteDatasetDataSegmentsAsResult(BatchDeleteDatasetDataSegmentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchDeleteDatasetDataSegmentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictingOperationException([NotNullWhen(true)] out ConflictingOperationException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchDeleteDatasetDataSegmentsRequest` | `src/AmazonIotSitewise/Requests/DataSegments/BatchDeleteDatasetDataSegmentsRequest.cs` |
| `DatasetsDataSegmentsBatchDeleteRequest` | `src/AmazonIotSitewise/Models/DatasetsDataSegmentsBatchDeleteRequest.cs` |
| `BatchDeleteDatasetDataSegmentsResponse` | `src/AmazonIotSitewise/Models/BatchDeleteDatasetDataSegmentsResponse.cs` |
| `BatchDeleteDatasetDataSegmentsError` | `src/AmazonIotSitewise/Errors/BatchDeleteDatasetDataSegmentsError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ConflictingOperationException` | `src/AmazonIotSitewise/Models/ConflictingOperationException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### BatchDisassociateDataSegmentsFromDataset

- **Auth**: `options.Sigv4`
- **Signature**: `BatchDisassociateDataSegmentsFromDataset(BatchDisassociateDataSegmentsFromDatasetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DatasetId`
- **Returns**: `BatchDisassociateDataSegmentsFromDatasetResponse`
- **Result**: `Task<ApiResult<BatchDisassociateDataSegmentsFromDatasetResponse, BatchDisassociateDataSegmentsFromDatasetError>> BatchDisassociateDataSegmentsFromDatasetAsResult(BatchDisassociateDataSegmentsFromDatasetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchDisassociateDataSegmentsFromDatasetError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictingOperationException([NotNullWhen(true)] out ConflictingOperationException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchDisassociateDataSegmentsFromDatasetRequest` | `src/AmazonIotSitewise/Requests/DataSegments/BatchDisassociateDataSegmentsFromDatasetRequest.cs` |
| `DatasetsDataSegmentsDisassociateRequest` | `src/AmazonIotSitewise/Models/DatasetsDataSegmentsDisassociateRequest.cs` |
| `BatchDisassociateDataSegmentsFromDatasetResponse` | `src/AmazonIotSitewise/Models/BatchDisassociateDataSegmentsFromDatasetResponse.cs` |
| `BatchDisassociateDataSegmentsFromDatasetError` | `src/AmazonIotSitewise/Errors/BatchDisassociateDataSegmentsFromDatasetError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ConflictingOperationException` | `src/AmazonIotSitewise/Models/ConflictingOperationException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### ListDatasetDataSegments

- **Auth**: `options.Sigv4`
- **Signature**: `ListDatasetDataSegments(ListDatasetDataSegmentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DatasetId`, `WorkspaceName`
- **Query params (wire ← C#)**: `workspaceName` ← `WorkspaceName`, `datasetVersion` ← `DatasetVersion`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListDatasetDataSegmentsResponse`
- **Result**: `Task<ApiResult<ListDatasetDataSegmentsResponse, ListDatasetDataSegmentsError>> ListDatasetDataSegmentsAsResult(ListDatasetDataSegmentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListDatasetDataSegmentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDatasetDataSegmentsRequest` | `src/AmazonIotSitewise/Requests/DataSegments/ListDatasetDataSegmentsRequest.cs` |
| `ListDatasetDataSegmentsResponse` | `src/AmazonIotSitewise/Models/ListDatasetDataSegmentsResponse.cs` |
| `ListDatasetDataSegmentsError` | `src/AmazonIotSitewise/Errors/ListDatasetDataSegmentsError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

