<!-- Generated file — do not edit; regenerated with the SDK. -->

# Gateways — operations

Accessor: `client.Gateways` · Source: `src/AmazonIotSitewise/Api/Gateways.cs` · 7 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateGateway

- **Auth**: `options.Sigv4`
- **Signature**: `CreateGateway(CreateGatewayRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateGatewayResponse`
- **Result**: `Task<ApiResult<CreateGatewayResponse, CreateGatewayError>> CreateGatewayAsResult(CreateGatewayRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateGatewayError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceAlreadyExistsException([NotNullWhen(true)] out ResourceAlreadyExistsException? value)` [409] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [410] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateGatewayRequest` | `src/AmazonIotSitewise/Requests/Gateways/CreateGatewayRequest.cs` |
| `Gateways20200301Request` | `src/AmazonIotSitewise/Models/Gateways20200301Request.cs` |
| `CreateGatewayResponse` | `src/AmazonIotSitewise/Models/CreateGatewayResponse.cs` |
| `CreateGatewayError` | `src/AmazonIotSitewise/Errors/CreateGatewayError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceAlreadyExistsException` | `src/AmazonIotSitewise/Models/ResourceAlreadyExistsException.cs` |
| `LimitExceededException` | `src/AmazonIotSitewise/Models/LimitExceededException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### DeleteGateway

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteGateway(DeleteGatewayRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GatewayId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DeleteGatewayError>> DeleteGatewayAsResult(DeleteGatewayRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteGatewayError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictingOperationException([NotNullWhen(true)] out ConflictingOperationException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteGatewayRequest` | `src/AmazonIotSitewise/Requests/Gateways/DeleteGatewayRequest.cs` |
| `DeleteGatewayError` | `src/AmazonIotSitewise/Errors/DeleteGatewayError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ConflictingOperationException` | `src/AmazonIotSitewise/Models/ConflictingOperationException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### DescribeGateway

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeGateway(DescribeGatewayRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GatewayId`
- **Returns**: `DescribeGatewayResponse`
- **Result**: `Task<ApiResult<DescribeGatewayResponse, DescribeGatewayError>> DescribeGatewayAsResult(DescribeGatewayRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeGatewayError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeGatewayRequest` | `src/AmazonIotSitewise/Requests/Gateways/DescribeGatewayRequest.cs` |
| `DescribeGatewayResponse` | `src/AmazonIotSitewise/Models/DescribeGatewayResponse.cs` |
| `DescribeGatewayError` | `src/AmazonIotSitewise/Errors/DescribeGatewayError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### DescribeGatewayCapabilityConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeGatewayCapabilityConfiguration(DescribeGatewayCapabilityConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GatewayId`, `CapabilityNamespace`
- **Returns**: `DescribeGatewayCapabilityConfigurationResponse`
- **Result**: `Task<ApiResult<DescribeGatewayCapabilityConfigurationResponse, DescribeGatewayCapabilityConfigurationError>> DescribeGatewayCapabilityConfigurationAsResult(DescribeGatewayCapabilityConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeGatewayCapabilityConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeGatewayCapabilityConfigurationRequest` | `src/AmazonIotSitewise/Requests/Gateways/DescribeGatewayCapabilityConfigurationRequest.cs` |
| `DescribeGatewayCapabilityConfigurationResponse` | `src/AmazonIotSitewise/Models/DescribeGatewayCapabilityConfigurationResponse.cs` |
| `DescribeGatewayCapabilityConfigurationError` | `src/AmazonIotSitewise/Errors/DescribeGatewayCapabilityConfigurationError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### ListGateways

- **Auth**: `options.Sigv4`
- **Signature**: `ListGateways(ListGatewaysRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListGatewaysResponse`
- **Result**: `Task<ApiResult<ListGatewaysResponse, ListGatewaysError>> ListGatewaysAsResult(ListGatewaysRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListGatewaysError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListGatewaysRequest` | `src/AmazonIotSitewise/Requests/Gateways/ListGatewaysRequest.cs` |
| `ListGatewaysResponse` | `src/AmazonIotSitewise/Models/ListGatewaysResponse.cs` |
| `ListGatewaysError` | `src/AmazonIotSitewise/Errors/ListGatewaysError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### UpdateGateway

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateGateway(UpdateGatewayRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GatewayId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, UpdateGatewayError>> UpdateGatewayAsResult(UpdateGatewayRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateGatewayError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictingOperationException([NotNullWhen(true)] out ConflictingOperationException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateGatewayRequest` | `src/AmazonIotSitewise/Requests/Gateways/UpdateGatewayRequest.cs` |
| `Gateways20200301RequestUpdateGateway` | `src/AmazonIotSitewise/Models/Gateways20200301RequestUpdateGateway.cs` |
| `UpdateGatewayError` | `src/AmazonIotSitewise/Errors/UpdateGatewayError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ConflictingOperationException` | `src/AmazonIotSitewise/Models/ConflictingOperationException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### UpdateGatewayCapabilityConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateGatewayCapabilityConfiguration(UpdateGatewayCapabilityConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GatewayId`
- **Returns**: `UpdateGatewayCapabilityConfigurationResponse`
- **Result**: `Task<ApiResult<UpdateGatewayCapabilityConfigurationResponse, UpdateGatewayCapabilityConfigurationError>> UpdateGatewayCapabilityConfigurationAsResult(UpdateGatewayCapabilityConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateGatewayCapabilityConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictingOperationException([NotNullWhen(true)] out ConflictingOperationException? value)` [409] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [410] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateGatewayCapabilityConfigurationRequest` | `src/AmazonIotSitewise/Requests/Gateways/UpdateGatewayCapabilityConfigurationRequest.cs` |
| `GatewaysCapability20200301Request` | `src/AmazonIotSitewise/Models/GatewaysCapability20200301Request.cs` |
| `UpdateGatewayCapabilityConfigurationResponse` | `src/AmazonIotSitewise/Models/UpdateGatewayCapabilityConfigurationResponse.cs` |
| `UpdateGatewayCapabilityConfigurationError` | `src/AmazonIotSitewise/Errors/UpdateGatewayCapabilityConfigurationError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ConflictingOperationException` | `src/AmazonIotSitewise/Models/ConflictingOperationException.cs` |
| `LimitExceededException` | `src/AmazonIotSitewise/Models/LimitExceededException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

