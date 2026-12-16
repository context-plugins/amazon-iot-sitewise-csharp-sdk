<!-- Generated file — do not edit; regenerated with the SDK. -->

# Properties — operations

Accessor: `client.Properties` · Source: `src/AmazonIotSitewise/Api/Properties.cs` · 12 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### BatchGetAssetPropertyAggregates

- **Auth**: `options.Sigv4`
- **Signature**: `BatchGetAssetPropertyAggregates(BatchGetAssetPropertyAggregatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `BatchGetAssetPropertyAggregatesResponse`
- **Result**: `Task<ApiResult<BatchGetAssetPropertyAggregatesResponse, BatchGetAssetPropertyAggregatesError>> BatchGetAssetPropertyAggregatesAsResult(BatchGetAssetPropertyAggregatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchGetAssetPropertyAggregatesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchGetAssetPropertyAggregatesRequest` | `src/AmazonIotSitewise/Requests/Properties/BatchGetAssetPropertyAggregatesRequest.cs` |
| `PropertiesBatchAggregatesRequest` | `src/AmazonIotSitewise/Models/PropertiesBatchAggregatesRequest.cs` |
| `BatchGetAssetPropertyAggregatesResponse` | `src/AmazonIotSitewise/Models/BatchGetAssetPropertyAggregatesResponse.cs` |
| `BatchGetAssetPropertyAggregatesError` | `src/AmazonIotSitewise/Errors/BatchGetAssetPropertyAggregatesError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotSitewise/Models/ServiceUnavailableException.cs` |

### BatchGetAssetPropertyValue

- **Auth**: `options.Sigv4`
- **Signature**: `BatchGetAssetPropertyValue(BatchGetAssetPropertyValueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `BatchGetAssetPropertyValueResponse`
- **Result**: `Task<ApiResult<BatchGetAssetPropertyValueResponse, BatchGetAssetPropertyValueError>> BatchGetAssetPropertyValueAsResult(BatchGetAssetPropertyValueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchGetAssetPropertyValueError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchGetAssetPropertyValueRequest` | `src/AmazonIotSitewise/Requests/Properties/BatchGetAssetPropertyValueRequest.cs` |
| `PropertiesBatchLatestRequest` | `src/AmazonIotSitewise/Models/PropertiesBatchLatestRequest.cs` |
| `BatchGetAssetPropertyValueResponse` | `src/AmazonIotSitewise/Models/BatchGetAssetPropertyValueResponse.cs` |
| `BatchGetAssetPropertyValueError` | `src/AmazonIotSitewise/Errors/BatchGetAssetPropertyValueError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotSitewise/Models/ServiceUnavailableException.cs` |

### BatchGetAssetPropertyValueHistory

- **Auth**: `options.Sigv4`
- **Signature**: `BatchGetAssetPropertyValueHistory(BatchGetAssetPropertyValueHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `BatchGetAssetPropertyValueHistoryResponse`
- **Result**: `Task<ApiResult<BatchGetAssetPropertyValueHistoryResponse, BatchGetAssetPropertyValueHistoryError>> BatchGetAssetPropertyValueHistoryAsResult(BatchGetAssetPropertyValueHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchGetAssetPropertyValueHistoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchGetAssetPropertyValueHistoryRequest` | `src/AmazonIotSitewise/Requests/Properties/BatchGetAssetPropertyValueHistoryRequest.cs` |
| `PropertiesBatchHistoryRequest` | `src/AmazonIotSitewise/Models/PropertiesBatchHistoryRequest.cs` |
| `BatchGetAssetPropertyValueHistoryResponse` | `src/AmazonIotSitewise/Models/BatchGetAssetPropertyValueHistoryResponse.cs` |
| `BatchGetAssetPropertyValueHistoryError` | `src/AmazonIotSitewise/Errors/BatchGetAssetPropertyValueHistoryError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotSitewise/Models/ServiceUnavailableException.cs` |

### BatchPutAssetPropertyValue

- **Auth**: `options.Sigv4`
- **Signature**: `BatchPutAssetPropertyValue(BatchPutAssetPropertyValueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `BatchPutAssetPropertyValueResponse`
- **Result**: `Task<ApiResult<BatchPutAssetPropertyValueResponse, BatchPutAssetPropertyValueError>> BatchPutAssetPropertyValueAsResult(BatchPutAssetPropertyValueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchPutAssetPropertyValueError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictingOperationException([NotNullWhen(true)] out ConflictingOperationException? value)` [409] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [410] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchPutAssetPropertyValueRequest` | `src/AmazonIotSitewise/Requests/Properties/BatchPutAssetPropertyValueRequest.cs` |
| `PropertiesRequest` | `src/AmazonIotSitewise/Models/PropertiesRequest.cs` |
| `BatchPutAssetPropertyValueResponse` | `src/AmazonIotSitewise/Models/BatchPutAssetPropertyValueResponse.cs` |
| `BatchPutAssetPropertyValueError` | `src/AmazonIotSitewise/Errors/BatchPutAssetPropertyValueError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ConflictingOperationException` | `src/AmazonIotSitewise/Models/ConflictingOperationException.cs` |
| `LimitExceededException` | `src/AmazonIotSitewise/Models/LimitExceededException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotSitewise/Models/ServiceUnavailableException.cs` |

### DescribeAssetProperty2

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeAssetProperty2(DescribeAssetProperty2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AssetId`, `PropertyId`
- **Returns**: `DescribeAssetPropertyResponse`
- **Result**: `Task<ApiResult<DescribeAssetPropertyResponse, DescribeAssetProperty2Error>> DescribeAssetProperty2AsResult(DescribeAssetProperty2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeAssetProperty2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeAssetProperty2Request` | `src/AmazonIotSitewise/Requests/Properties/DescribeAssetProperty2Request.cs` |
| `DescribeAssetPropertyResponse` | `src/AmazonIotSitewise/Models/DescribeAssetPropertyResponse.cs` |
| `DescribeAssetProperty2Error` | `src/AmazonIotSitewise/Errors/DescribeAssetProperty2Error.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### GetAssetPropertyAggregates

- **Auth**: `options.Sigv4`
- **Signature**: `GetAssetPropertyAggregates(GetAssetPropertyAggregatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AggregateTypes`, `Resolution`, `StartDate`, `EndDate`
- **Query params (wire ← C#)**: `aggregateTypes` ← `AggregateTypes`, `resolution` ← `Resolution`, `startDate` ← `StartDate`, `endDate` ← `EndDate`, `assetId` ← `AssetId`, `propertyId` ← `PropertyId`, `propertyAlias` ← `PropertyAlias`, `qualities` ← `Qualities`, `timeOrdering` ← `TimeOrdering`, `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `GetAssetPropertyAggregatesResponse`
- **Result**: `Task<ApiResult<GetAssetPropertyAggregatesResponse, GetAssetPropertyAggregatesError>> GetAssetPropertyAggregatesAsResult(GetAssetPropertyAggregatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetAssetPropertyAggregatesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAssetPropertyAggregatesRequest` | `src/AmazonIotSitewise/Requests/Properties/GetAssetPropertyAggregatesRequest.cs` |
| `AggregateType` | `src/AmazonIotSitewise/Models/Enums/AggregateType.cs` |
| `QualityVariantCccbdl` | `src/AmazonIotSitewise/Models/Enums/QualityVariantCccbdl.cs` |
| `TimeOrderingVariantVepcou` | `src/AmazonIotSitewise/Models/Enums/TimeOrderingVariantVepcou.cs` |
| `GetAssetPropertyAggregatesResponse` | `src/AmazonIotSitewise/Models/GetAssetPropertyAggregatesResponse.cs` |
| `GetAssetPropertyAggregatesError` | `src/AmazonIotSitewise/Errors/GetAssetPropertyAggregatesError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotSitewise/Models/ServiceUnavailableException.cs` |

### GetAssetPropertyValue

- **Auth**: `options.Sigv4`
- **Signature**: `GetAssetPropertyValue(GetAssetPropertyValueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `assetId` ← `AssetId`, `propertyId` ← `PropertyId`, `propertyAlias` ← `PropertyAlias`
- **Returns**: `GetAssetPropertyValueResponse`
- **Result**: `Task<ApiResult<GetAssetPropertyValueResponse, GetAssetPropertyValueError>> GetAssetPropertyValueAsResult(GetAssetPropertyValueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetAssetPropertyValueError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAssetPropertyValueRequest` | `src/AmazonIotSitewise/Requests/Properties/GetAssetPropertyValueRequest.cs` |
| `GetAssetPropertyValueResponse` | `src/AmazonIotSitewise/Models/GetAssetPropertyValueResponse.cs` |
| `GetAssetPropertyValueError` | `src/AmazonIotSitewise/Errors/GetAssetPropertyValueError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotSitewise/Models/ServiceUnavailableException.cs` |

### GetAssetPropertyValueHistory

- **Auth**: `options.Sigv4`
- **Signature**: `GetAssetPropertyValueHistory(GetAssetPropertyValueHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `assetId` ← `AssetId`, `propertyId` ← `PropertyId`, `propertyAlias` ← `PropertyAlias`, `startDate` ← `StartDate`, `endDate` ← `EndDate`, `qualities` ← `Qualities`, `timeOrdering` ← `TimeOrdering`, `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `GetAssetPropertyValueHistoryResponse`
- **Result**: `Task<ApiResult<GetAssetPropertyValueHistoryResponse, GetAssetPropertyValueHistoryError>> GetAssetPropertyValueHistoryAsResult(GetAssetPropertyValueHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetAssetPropertyValueHistoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAssetPropertyValueHistoryRequest` | `src/AmazonIotSitewise/Requests/Properties/GetAssetPropertyValueHistoryRequest.cs` |
| `QualityVariantCccbdl` | `src/AmazonIotSitewise/Models/Enums/QualityVariantCccbdl.cs` |
| `TimeOrderingVariantVepcou` | `src/AmazonIotSitewise/Models/Enums/TimeOrderingVariantVepcou.cs` |
| `GetAssetPropertyValueHistoryResponse` | `src/AmazonIotSitewise/Models/GetAssetPropertyValueHistoryResponse.cs` |
| `GetAssetPropertyValueHistoryError` | `src/AmazonIotSitewise/Errors/GetAssetPropertyValueHistoryError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotSitewise/Models/ServiceUnavailableException.cs` |

### GetInterpolatedAssetPropertyValues

- **Auth**: `options.Sigv4`
- **Signature**: `GetInterpolatedAssetPropertyValues(GetInterpolatedAssetPropertyValuesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `StartTimeInSeconds`, `EndTimeInSeconds`, `Quality`, `IntervalInSeconds`, `Type`
- **Query params (wire ← C#)**: `startTimeInSeconds` ← `StartTimeInSeconds`, `endTimeInSeconds` ← `EndTimeInSeconds`, `quality` ← `Quality`, `intervalInSeconds` ← `IntervalInSeconds`, `type` ← `Type`, `assetId` ← `AssetId`, `propertyId` ← `PropertyId`, `propertyAlias` ← `PropertyAlias`, `startTimeOffsetInNanos` ← `StartTimeOffsetInNanos`, `endTimeOffsetInNanos` ← `EndTimeOffsetInNanos`, `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`, `intervalWindowInSeconds` ← `IntervalWindowInSeconds`
- **Returns**: `GetInterpolatedAssetPropertyValuesResponse`
- **Result**: `Task<ApiResult<GetInterpolatedAssetPropertyValuesResponse, GetInterpolatedAssetPropertyValuesError>> GetInterpolatedAssetPropertyValuesAsResult(GetInterpolatedAssetPropertyValuesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetInterpolatedAssetPropertyValuesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetInterpolatedAssetPropertyValuesRequest` | `src/AmazonIotSitewise/Requests/Properties/GetInterpolatedAssetPropertyValuesRequest.cs` |
| `QualityVariantCccbdl` | `src/AmazonIotSitewise/Models/Enums/QualityVariantCccbdl.cs` |
| `GetInterpolatedAssetPropertyValuesResponse` | `src/AmazonIotSitewise/Models/GetInterpolatedAssetPropertyValuesResponse.cs` |
| `GetInterpolatedAssetPropertyValuesError` | `src/AmazonIotSitewise/Errors/GetInterpolatedAssetPropertyValuesError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotSitewise/Models/ServiceUnavailableException.cs` |

### ListAssetModelProperties2

- **Auth**: `options.Sigv4`
- **Signature**: `ListAssetModelProperties2(ListAssetModelProperties2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AssetModelId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`, `filter` ← `Filter`, `assetModelVersion` ← `AssetModelVersion`
- **Returns**: `ListAssetModelPropertiesResponse`
- **Result**: `Task<ApiResult<ListAssetModelPropertiesResponse, ListAssetModelProperties2Error>> ListAssetModelProperties2AsResult(ListAssetModelProperties2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListAssetModelProperties2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAssetModelProperties2Request` | `src/AmazonIotSitewise/Requests/Properties/ListAssetModelProperties2Request.cs` |
| `Filter` | `src/AmazonIotSitewise/Models/Enums/Filter.cs` |
| `ListAssetModelPropertiesResponse` | `src/AmazonIotSitewise/Models/ListAssetModelPropertiesResponse.cs` |
| `ListAssetModelProperties2Error` | `src/AmazonIotSitewise/Errors/ListAssetModelProperties2Error.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### ListAssetProperties2

- **Auth**: `options.Sigv4`
- **Signature**: `ListAssetProperties2(ListAssetProperties2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AssetId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`, `filter` ← `Filter`
- **Returns**: `ListAssetPropertiesResponse`
- **Result**: `Task<ApiResult<ListAssetPropertiesResponse, ListAssetProperties2Error>> ListAssetProperties2AsResult(ListAssetProperties2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListAssetProperties2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAssetProperties2Request` | `src/AmazonIotSitewise/Requests/Properties/ListAssetProperties2Request.cs` |
| `Filter` | `src/AmazonIotSitewise/Models/Enums/Filter.cs` |
| `ListAssetPropertiesResponse` | `src/AmazonIotSitewise/Models/ListAssetPropertiesResponse.cs` |
| `ListAssetProperties2Error` | `src/AmazonIotSitewise/Errors/ListAssetProperties2Error.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### UpdateAssetProperty2

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateAssetProperty2(UpdateAssetProperty2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AssetId`, `PropertyId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, UpdateAssetProperty2Error>> UpdateAssetProperty2AsResult(UpdateAssetProperty2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateAssetProperty2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictingOperationException([NotNullWhen(true)] out ConflictingOperationException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateAssetProperty2Request` | `src/AmazonIotSitewise/Requests/Properties/UpdateAssetProperty2Request.cs` |
| `AssetsPropertiesRequest` | `src/AmazonIotSitewise/Models/AssetsPropertiesRequest.cs` |
| `UpdateAssetProperty2Error` | `src/AmazonIotSitewise/Errors/UpdateAssetProperty2Error.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ConflictingOperationException` | `src/AmazonIotSitewise/Models/ConflictingOperationException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

