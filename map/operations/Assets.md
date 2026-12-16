<!-- Generated file — do not edit; regenerated with the SDK. -->

# Assets — operations

Accessor: `client.Assets` · Source: `src/AmazonIotSitewise/Api/Assets.cs` · 15 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AssociateAssets

- **Auth**: `options.Sigv4`
- **Signature**: `AssociateAssets(AssociateAssetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AssetId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, AssociateAssetsError>> AssociateAssetsAsResult(AssociateAssetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AssociateAssetsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictingOperationException([NotNullWhen(true)] out ConflictingOperationException? value)` [409] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [410] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssociateAssetsRequest` | `src/AmazonIotSitewise/Requests/Assets/AssociateAssetsRequest.cs` |
| `AssetsAssociateRequest` | `src/AmazonIotSitewise/Models/AssetsAssociateRequest.cs` |
| `AssociateAssetsError` | `src/AmazonIotSitewise/Errors/AssociateAssetsError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ConflictingOperationException` | `src/AmazonIotSitewise/Models/ConflictingOperationException.cs` |
| `LimitExceededException` | `src/AmazonIotSitewise/Models/LimitExceededException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### BatchAssociateProjectAssets

- **Auth**: `options.Sigv4`
- **Signature**: `BatchAssociateProjectAssets(BatchAssociateProjectAssetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProjectId`
- **Returns**: `BatchAssociateProjectAssetsResponse`
- **Result**: `Task<ApiResult<BatchAssociateProjectAssetsResponse, BatchAssociateProjectAssetsError>> BatchAssociateProjectAssetsAsResult(BatchAssociateProjectAssetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchAssociateProjectAssetsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [410] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchAssociateProjectAssetsRequest` | `src/AmazonIotSitewise/Requests/Assets/BatchAssociateProjectAssetsRequest.cs` |
| `ProjectsAssetsAssociateRequest` | `src/AmazonIotSitewise/Models/ProjectsAssetsAssociateRequest.cs` |
| `BatchAssociateProjectAssetsResponse` | `src/AmazonIotSitewise/Models/BatchAssociateProjectAssetsResponse.cs` |
| `BatchAssociateProjectAssetsError` | `src/AmazonIotSitewise/Errors/BatchAssociateProjectAssetsError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `LimitExceededException` | `src/AmazonIotSitewise/Models/LimitExceededException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### BatchDisassociateProjectAssets

- **Auth**: `options.Sigv4`
- **Signature**: `BatchDisassociateProjectAssets(BatchDisassociateProjectAssetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProjectId`
- **Returns**: `BatchDisassociateProjectAssetsResponse`
- **Result**: `Task<ApiResult<BatchDisassociateProjectAssetsResponse, BatchDisassociateProjectAssetsError>> BatchDisassociateProjectAssetsAsResult(BatchDisassociateProjectAssetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchDisassociateProjectAssetsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchDisassociateProjectAssetsRequest` | `src/AmazonIotSitewise/Requests/Assets/BatchDisassociateProjectAssetsRequest.cs` |
| `ProjectsAssetsDisassociateRequest` | `src/AmazonIotSitewise/Models/ProjectsAssetsDisassociateRequest.cs` |
| `BatchDisassociateProjectAssetsResponse` | `src/AmazonIotSitewise/Models/BatchDisassociateProjectAssetsResponse.cs` |
| `BatchDisassociateProjectAssetsError` | `src/AmazonIotSitewise/Errors/BatchDisassociateProjectAssetsError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### CreateAsset

- **Auth**: `options.Sigv4`
- **Signature**: `CreateAsset(CreateAssetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateAssetResponse`
- **Result**: `Task<ApiResult<CreateAssetResponse, CreateAssetError>> CreateAssetAsResult(CreateAssetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateAssetError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictingOperationException([NotNullWhen(true)] out ConflictingOperationException? value)` [409] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [410] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateAssetRequest` | `src/AmazonIotSitewise/Requests/Assets/CreateAssetRequest.cs` |
| `AssetsRequest` | `src/AmazonIotSitewise/Models/AssetsRequest.cs` |
| `CreateAssetResponse` | `src/AmazonIotSitewise/Models/CreateAssetResponse.cs` |
| `CreateAssetError` | `src/AmazonIotSitewise/Errors/CreateAssetError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ConflictingOperationException` | `src/AmazonIotSitewise/Models/ConflictingOperationException.cs` |
| `LimitExceededException` | `src/AmazonIotSitewise/Models/LimitExceededException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### DeleteAsset

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteAsset(DeleteAssetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AssetId`
- **Query params (wire ← C#)**: `clientToken` ← `ClientToken`
- **Returns**: `DeleteAssetResponse`
- **Result**: `Task<ApiResult<DeleteAssetResponse, DeleteAssetError>> DeleteAssetAsResult(DeleteAssetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteAssetError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictingOperationException([NotNullWhen(true)] out ConflictingOperationException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAssetRequest` | `src/AmazonIotSitewise/Requests/Assets/DeleteAssetRequest.cs` |
| `DeleteAssetResponse` | `src/AmazonIotSitewise/Models/DeleteAssetResponse.cs` |
| `DeleteAssetError` | `src/AmazonIotSitewise/Errors/DeleteAssetError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ConflictingOperationException` | `src/AmazonIotSitewise/Models/ConflictingOperationException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### DescribeAsset

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeAsset(DescribeAssetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AssetId`
- **Query params (wire ← C#)**: `excludeProperties` ← `ExcludeProperties`
- **Returns**: `DescribeAssetResponse`
- **Result**: `Task<ApiResult<DescribeAssetResponse, DescribeAssetError>> DescribeAssetAsResult(DescribeAssetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeAssetError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeAssetRequest` | `src/AmazonIotSitewise/Requests/Assets/DescribeAssetRequest.cs` |
| `DescribeAssetResponse` | `src/AmazonIotSitewise/Models/DescribeAssetResponse.cs` |
| `DescribeAssetError` | `src/AmazonIotSitewise/Errors/DescribeAssetError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### DescribeAssetProperty

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeAssetProperty(DescribeAssetPropertyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AssetId`, `PropertyId`
- **Returns**: `DescribeAssetPropertyResponse`
- **Result**: `Task<ApiResult<DescribeAssetPropertyResponse, DescribeAssetPropertyError>> DescribeAssetPropertyAsResult(DescribeAssetPropertyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeAssetPropertyError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeAssetPropertyRequest` | `src/AmazonIotSitewise/Requests/Assets/DescribeAssetPropertyRequest.cs` |
| `DescribeAssetPropertyResponse` | `src/AmazonIotSitewise/Models/DescribeAssetPropertyResponse.cs` |
| `DescribeAssetPropertyError` | `src/AmazonIotSitewise/Errors/DescribeAssetPropertyError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### DisassociateAssets

- **Auth**: `options.Sigv4`
- **Signature**: `DisassociateAssets(DisassociateAssetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AssetId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DisassociateAssetsError>> DisassociateAssetsAsResult(DisassociateAssetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisassociateAssetsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictingOperationException([NotNullWhen(true)] out ConflictingOperationException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisassociateAssetsRequest` | `src/AmazonIotSitewise/Requests/Assets/DisassociateAssetsRequest.cs` |
| `AssetsDisassociateRequest` | `src/AmazonIotSitewise/Models/AssetsDisassociateRequest.cs` |
| `DisassociateAssetsError` | `src/AmazonIotSitewise/Errors/DisassociateAssetsError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ConflictingOperationException` | `src/AmazonIotSitewise/Models/ConflictingOperationException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### ListAssetProperties

- **Auth**: `options.Sigv4`
- **Signature**: `ListAssetProperties(ListAssetPropertiesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AssetId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`, `filter` ← `Filter`
- **Returns**: `ListAssetPropertiesResponse`
- **Result**: `Task<ApiResult<ListAssetPropertiesResponse, ListAssetPropertiesError>> ListAssetPropertiesAsResult(ListAssetPropertiesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListAssetPropertiesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAssetPropertiesRequest` | `src/AmazonIotSitewise/Requests/Assets/ListAssetPropertiesRequest.cs` |
| `FilterListAssetProperties` | `src/AmazonIotSitewise/Models/Enums/FilterListAssetProperties.cs` |
| `ListAssetPropertiesResponse` | `src/AmazonIotSitewise/Models/ListAssetPropertiesResponse.cs` |
| `ListAssetPropertiesError` | `src/AmazonIotSitewise/Errors/ListAssetPropertiesError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### ListAssetRelationships

- **Auth**: `options.Sigv4`
- **Signature**: `ListAssetRelationships(ListAssetRelationshipsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AssetId`, `TraversalType`
- **Query params (wire ← C#)**: `traversalType` ← `TraversalType`, `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListAssetRelationshipsResponse`
- **Result**: `Task<ApiResult<ListAssetRelationshipsResponse, ListAssetRelationshipsError>> ListAssetRelationshipsAsResult(ListAssetRelationshipsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListAssetRelationshipsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAssetRelationshipsRequest` | `src/AmazonIotSitewise/Requests/Assets/ListAssetRelationshipsRequest.cs` |
| `TraversalType` | `src/AmazonIotSitewise/Models/Enums/TraversalType.cs` |
| `ListAssetRelationshipsResponse` | `src/AmazonIotSitewise/Models/ListAssetRelationshipsResponse.cs` |
| `ListAssetRelationshipsError` | `src/AmazonIotSitewise/Errors/ListAssetRelationshipsError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### ListAssets

- **Auth**: `options.Sigv4`
- **Signature**: `ListAssets(ListAssetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`, `assetModelId` ← `AssetModelId`, `filter` ← `Filter`
- **Returns**: `ListAssetsResponse`
- **Result**: `Task<ApiResult<ListAssetsResponse, ListAssetsError>> ListAssetsAsResult(ListAssetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListAssetsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAssetsRequest` | `src/AmazonIotSitewise/Requests/Assets/ListAssetsRequest.cs` |
| `FilterAwsIoTSiteWiseAssetsApi` | `src/AmazonIotSitewise/Models/Enums/FilterAwsIoTSiteWiseAssetsApi.cs` |
| `ListAssetsResponse` | `src/AmazonIotSitewise/Models/ListAssetsResponse.cs` |
| `ListAssetsError` | `src/AmazonIotSitewise/Errors/ListAssetsError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### ListAssociatedAssets

- **Auth**: `options.Sigv4`
- **Signature**: `ListAssociatedAssets(ListAssociatedAssetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AssetId`
- **Query params (wire ← C#)**: `hierarchyId` ← `HierarchyId`, `traversalDirection` ← `TraversalDirection`, `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListAssociatedAssetsResponse`
- **Result**: `Task<ApiResult<ListAssociatedAssetsResponse, ListAssociatedAssetsError>> ListAssociatedAssetsAsResult(ListAssociatedAssetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListAssociatedAssetsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAssociatedAssetsRequest` | `src/AmazonIotSitewise/Requests/Assets/ListAssociatedAssetsRequest.cs` |
| `TraversalDirection` | `src/AmazonIotSitewise/Models/Enums/TraversalDirection.cs` |
| `ListAssociatedAssetsResponse` | `src/AmazonIotSitewise/Models/ListAssociatedAssetsResponse.cs` |
| `ListAssociatedAssetsError` | `src/AmazonIotSitewise/Errors/ListAssociatedAssetsError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### ListProjectAssets

- **Auth**: `options.Sigv4`
- **Signature**: `ListProjectAssets(ListProjectAssetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProjectId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListProjectAssetsResponse`
- **Result**: `Task<ApiResult<ListProjectAssetsResponse, ListProjectAssetsError>> ListProjectAssetsAsResult(ListProjectAssetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListProjectAssetsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListProjectAssetsRequest` | `src/AmazonIotSitewise/Requests/Assets/ListProjectAssetsRequest.cs` |
| `ListProjectAssetsResponse` | `src/AmazonIotSitewise/Models/ListProjectAssetsResponse.cs` |
| `ListProjectAssetsError` | `src/AmazonIotSitewise/Errors/ListProjectAssetsError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### UpdateAsset

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateAsset(UpdateAssetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AssetId`
- **Returns**: `UpdateAssetResponse`
- **Result**: `Task<ApiResult<UpdateAssetResponse, UpdateAssetError>> UpdateAssetAsResult(UpdateAssetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateAssetError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictingOperationException([NotNullWhen(true)] out ConflictingOperationException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateAssetRequest` | `src/AmazonIotSitewise/Requests/Assets/UpdateAssetRequest.cs` |
| `AssetsRequestUpdateAsset` | `src/AmazonIotSitewise/Models/AssetsRequestUpdateAsset.cs` |
| `UpdateAssetResponse` | `src/AmazonIotSitewise/Models/UpdateAssetResponse.cs` |
| `UpdateAssetError` | `src/AmazonIotSitewise/Errors/UpdateAssetError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ConflictingOperationException` | `src/AmazonIotSitewise/Models/ConflictingOperationException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### UpdateAssetProperty

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateAssetProperty(UpdateAssetPropertyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AssetId`, `PropertyId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, UpdateAssetPropertyError>> UpdateAssetPropertyAsResult(UpdateAssetPropertyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateAssetPropertyError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictingOperationException([NotNullWhen(true)] out ConflictingOperationException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateAssetPropertyRequest` | `src/AmazonIotSitewise/Requests/Assets/UpdateAssetPropertyRequest.cs` |
| `AssetsPropertiesRequest` | `src/AmazonIotSitewise/Models/AssetsPropertiesRequest.cs` |
| `UpdateAssetPropertyError` | `src/AmazonIotSitewise/Errors/UpdateAssetPropertyError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ConflictingOperationException` | `src/AmazonIotSitewise/Models/ConflictingOperationException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

