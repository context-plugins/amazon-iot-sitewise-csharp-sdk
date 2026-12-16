<!-- Generated file — do not edit; regenerated with the SDK. -->

# TimeSeries — operations

Accessor: `client.TimeSeries` · Source: `src/AmazonIotSitewise/Api/TimeSeries.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AssociateTimeSeriesToAssetProperty

- **Auth**: `options.Sigv4`
- **Signature**: `AssociateTimeSeriesToAssetProperty(AssociateTimeSeriesToAssetPropertyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Alias`, `AssetId`, `PropertyId`
- **Query params (wire ← C#)**: `alias` ← `Alias`, `assetId` ← `AssetId`, `propertyId` ← `PropertyId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, AssociateTimeSeriesToAssetPropertyError>> AssociateTimeSeriesToAssetPropertyAsResult(AssociateTimeSeriesToAssetPropertyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AssociateTimeSeriesToAssetPropertyError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictingOperationException([NotNullWhen(true)] out ConflictingOperationException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssociateTimeSeriesToAssetPropertyRequest` | `src/AmazonIotSitewise/Requests/TimeSeries/AssociateTimeSeriesToAssetPropertyRequest.cs` |
| `TimeseriesAssociateRequest` | `src/AmazonIotSitewise/Models/TimeseriesAssociateRequest.cs` |
| `AssociateTimeSeriesToAssetPropertyError` | `src/AmazonIotSitewise/Errors/AssociateTimeSeriesToAssetPropertyError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ConflictingOperationException` | `src/AmazonIotSitewise/Models/ConflictingOperationException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### DeleteTimeSeries

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteTimeSeries(DeleteTimeSeriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `alias` ← `Alias`, `assetId` ← `AssetId`, `propertyId` ← `PropertyId`, `workspaceName` ← `WorkspaceName`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DeleteTimeSeriesError>> DeleteTimeSeriesAsResult(DeleteTimeSeriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteTimeSeriesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictingOperationException([NotNullWhen(true)] out ConflictingOperationException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteTimeSeriesRequest` | `src/AmazonIotSitewise/Requests/TimeSeries/DeleteTimeSeriesRequest.cs` |
| `TimeseriesDeleteRequest` | `src/AmazonIotSitewise/Models/TimeseriesDeleteRequest.cs` |
| `DeleteTimeSeriesError` | `src/AmazonIotSitewise/Errors/DeleteTimeSeriesError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ConflictingOperationException` | `src/AmazonIotSitewise/Models/ConflictingOperationException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### DescribeTimeSeries

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeTimeSeries(DescribeTimeSeriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `alias` ← `Alias`, `assetId` ← `AssetId`, `propertyId` ← `PropertyId`, `workspaceName` ← `WorkspaceName`
- **Returns**: `DescribeTimeSeriesResponse`
- **Result**: `Task<ApiResult<DescribeTimeSeriesResponse, DescribeTimeSeriesError>> DescribeTimeSeriesAsResult(DescribeTimeSeriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeTimeSeriesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeTimeSeriesRequest` | `src/AmazonIotSitewise/Requests/TimeSeries/DescribeTimeSeriesRequest.cs` |
| `DescribeTimeSeriesResponse` | `src/AmazonIotSitewise/Models/DescribeTimeSeriesResponse.cs` |
| `DescribeTimeSeriesError` | `src/AmazonIotSitewise/Errors/DescribeTimeSeriesError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### DisassociateTimeSeriesFromAssetProperty

- **Auth**: `options.Sigv4`
- **Signature**: `DisassociateTimeSeriesFromAssetProperty(DisassociateTimeSeriesFromAssetPropertyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Alias`, `AssetId`, `PropertyId`
- **Query params (wire ← C#)**: `alias` ← `Alias`, `assetId` ← `AssetId`, `propertyId` ← `PropertyId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DisassociateTimeSeriesFromAssetPropertyError>> DisassociateTimeSeriesFromAssetPropertyAsResult(DisassociateTimeSeriesFromAssetPropertyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisassociateTimeSeriesFromAssetPropertyError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictingOperationException([NotNullWhen(true)] out ConflictingOperationException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisassociateTimeSeriesFromAssetPropertyRequest` | `src/AmazonIotSitewise/Requests/TimeSeries/DisassociateTimeSeriesFromAssetPropertyRequest.cs` |
| `TimeseriesDisassociateRequest` | `src/AmazonIotSitewise/Models/TimeseriesDisassociateRequest.cs` |
| `DisassociateTimeSeriesFromAssetPropertyError` | `src/AmazonIotSitewise/Errors/DisassociateTimeSeriesFromAssetPropertyError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ConflictingOperationException` | `src/AmazonIotSitewise/Models/ConflictingOperationException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### ListTimeSeries

- **Auth**: `options.Sigv4`
- **Signature**: `ListTimeSeries(ListTimeSeriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`, `assetId` ← `AssetId`, `aliasPrefix` ← `AliasPrefix`, `timeSeriesType` ← `TimeSeriesType`, `workspaceName` ← `WorkspaceName`
- **Returns**: `ListTimeSeriesResponse`
- **Result**: `Task<ApiResult<ListTimeSeriesResponse, ListTimeSeriesError>> ListTimeSeriesAsResult(ListTimeSeriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListTimeSeriesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTimeSeriesRequest` | `src/AmazonIotSitewise/Requests/TimeSeries/ListTimeSeriesRequest.cs` |
| `TimeSeriesType` | `src/AmazonIotSitewise/Models/Enums/TimeSeriesType.cs` |
| `ListTimeSeriesResponse` | `src/AmazonIotSitewise/Models/ListTimeSeriesResponse.cs` |
| `ListTimeSeriesError` | `src/AmazonIotSitewise/Errors/ListTimeSeriesError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

