<!-- Generated file — do not edit; regenerated with the SDK. -->

# Dashboards — operations

Accessor: `client.Dashboards` · Source: `src/AmazonIotSitewise/Api/Dashboards.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateDashboard

- **Auth**: `options.Sigv4`
- **Signature**: `CreateDashboard(CreateDashboardRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateDashboardResponse`
- **Result**: `Task<ApiResult<CreateDashboardResponse, CreateDashboardError>> CreateDashboardAsResult(CreateDashboardRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateDashboardError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [410] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateDashboardRequest` | `src/AmazonIotSitewise/Requests/Dashboards/CreateDashboardRequest.cs` |
| `DashboardsRequest` | `src/AmazonIotSitewise/Models/DashboardsRequest.cs` |
| `CreateDashboardResponse` | `src/AmazonIotSitewise/Models/CreateDashboardResponse.cs` |
| `CreateDashboardError` | `src/AmazonIotSitewise/Errors/CreateDashboardError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `LimitExceededException` | `src/AmazonIotSitewise/Models/LimitExceededException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### DeleteDashboard

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteDashboard(DeleteDashboardRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DashboardId`
- **Query params (wire ← C#)**: `clientToken` ← `ClientToken`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteDashboardError>> DeleteDashboardAsResult(DeleteDashboardRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteDashboardError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteDashboardRequest` | `src/AmazonIotSitewise/Requests/Dashboards/DeleteDashboardRequest.cs` |
| `DeleteDashboardError` | `src/AmazonIotSitewise/Errors/DeleteDashboardError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### DescribeDashboard

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeDashboard(DescribeDashboardRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DashboardId`
- **Returns**: `DescribeDashboardResponse`
- **Result**: `Task<ApiResult<DescribeDashboardResponse, DescribeDashboardError>> DescribeDashboardAsResult(DescribeDashboardRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeDashboardError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeDashboardRequest` | `src/AmazonIotSitewise/Requests/Dashboards/DescribeDashboardRequest.cs` |
| `DescribeDashboardResponse` | `src/AmazonIotSitewise/Models/DescribeDashboardResponse.cs` |
| `DescribeDashboardError` | `src/AmazonIotSitewise/Errors/DescribeDashboardError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### ListDashboards

- **Auth**: `options.Sigv4`
- **Signature**: `ListDashboards(ListDashboardsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProjectId`
- **Query params (wire ← C#)**: `projectId` ← `ProjectId`, `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListDashboardsResponse`
- **Result**: `Task<ApiResult<ListDashboardsResponse, ListDashboardsError>> ListDashboardsAsResult(ListDashboardsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListDashboardsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDashboardsRequest` | `src/AmazonIotSitewise/Requests/Dashboards/ListDashboardsRequest.cs` |
| `ListDashboardsResponse` | `src/AmazonIotSitewise/Models/ListDashboardsResponse.cs` |
| `ListDashboardsError` | `src/AmazonIotSitewise/Errors/ListDashboardsError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### UpdateDashboard

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateDashboard(UpdateDashboardRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DashboardId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateDashboardError>> UpdateDashboardAsResult(UpdateDashboardRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateDashboardError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateDashboardRequest` | `src/AmazonIotSitewise/Requests/Dashboards/UpdateDashboardRequest.cs` |
| `DashboardsRequestUpdateDashboard` | `src/AmazonIotSitewise/Models/DashboardsRequestUpdateDashboard.cs` |
| `UpdateDashboardError` | `src/AmazonIotSitewise/Errors/UpdateDashboardError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

