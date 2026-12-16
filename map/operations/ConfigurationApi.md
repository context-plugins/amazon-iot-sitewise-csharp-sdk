<!-- Generated file — do not edit; regenerated with the SDK. -->

# ConfigurationApi — operations

Accessor: `client.ConfigurationApi` · Source: `src/AmazonIotSitewise/Api/ConfigurationApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DescribeDefaultEncryptionConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeDefaultEncryptionConfiguration(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `DescribeDefaultEncryptionConfigurationResponse`
- **Result**: `Task<ApiResult<DescribeDefaultEncryptionConfigurationResponse, DescribeDefaultEncryptionConfigurationError>> DescribeDefaultEncryptionConfigurationAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeDefaultEncryptionConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeDefaultEncryptionConfigurationResponse` | `src/AmazonIotSitewise/Models/DescribeDefaultEncryptionConfigurationResponse.cs` |
| `DescribeDefaultEncryptionConfigurationError` | `src/AmazonIotSitewise/Errors/DescribeDefaultEncryptionConfigurationError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### DescribeStorageConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeStorageConfiguration(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `DescribeStorageConfigurationResponse`
- **Result**: `Task<ApiResult<DescribeStorageConfigurationResponse, DescribeStorageConfigurationError>> DescribeStorageConfigurationAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeStorageConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictingOperationException([NotNullWhen(true)] out ConflictingOperationException? value)` [409] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [410] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeStorageConfigurationResponse` | `src/AmazonIotSitewise/Models/DescribeStorageConfigurationResponse.cs` |
| `DescribeStorageConfigurationError` | `src/AmazonIotSitewise/Errors/DescribeStorageConfigurationError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ConflictingOperationException` | `src/AmazonIotSitewise/Models/ConflictingOperationException.cs` |
| `LimitExceededException` | `src/AmazonIotSitewise/Models/LimitExceededException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### PutDefaultEncryptionConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `PutDefaultEncryptionConfiguration(PutDefaultEncryptionConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `PutDefaultEncryptionConfigurationResponse`
- **Result**: `Task<ApiResult<PutDefaultEncryptionConfigurationResponse, PutDefaultEncryptionConfigurationError>> PutDefaultEncryptionConfigurationAsResult(PutDefaultEncryptionConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutDefaultEncryptionConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictingOperationException([NotNullWhen(true)] out ConflictingOperationException? value)` [409] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [410] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutDefaultEncryptionConfigurationRequest` | `src/AmazonIotSitewise/Requests/ConfigurationApi/PutDefaultEncryptionConfigurationRequest.cs` |
| `ConfigurationAccountEncryptionRequest` | `src/AmazonIotSitewise/Models/ConfigurationAccountEncryptionRequest.cs` |
| `PutDefaultEncryptionConfigurationResponse` | `src/AmazonIotSitewise/Models/PutDefaultEncryptionConfigurationResponse.cs` |
| `PutDefaultEncryptionConfigurationError` | `src/AmazonIotSitewise/Errors/PutDefaultEncryptionConfigurationError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ConflictingOperationException` | `src/AmazonIotSitewise/Models/ConflictingOperationException.cs` |
| `LimitExceededException` | `src/AmazonIotSitewise/Models/LimitExceededException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### PutStorageConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `PutStorageConfiguration(PutStorageConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `PutStorageConfigurationResponse`
- **Result**: `Task<ApiResult<PutStorageConfigurationResponse, PutStorageConfigurationError>> PutStorageConfigurationAsResult(PutStorageConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutStorageConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictingOperationException([NotNullWhen(true)] out ConflictingOperationException? value)` [409] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [410] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutStorageConfigurationRequest` | `src/AmazonIotSitewise/Requests/ConfigurationApi/PutStorageConfigurationRequest.cs` |
| `ConfigurationAccountStorageRequest` | `src/AmazonIotSitewise/Models/ConfigurationAccountStorageRequest.cs` |
| `PutStorageConfigurationResponse` | `src/AmazonIotSitewise/Models/PutStorageConfigurationResponse.cs` |
| `PutStorageConfigurationError` | `src/AmazonIotSitewise/Errors/PutStorageConfigurationError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ConflictingOperationException` | `src/AmazonIotSitewise/Models/ConflictingOperationException.cs` |
| `LimitExceededException` | `src/AmazonIotSitewise/Models/LimitExceededException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

