<!-- Generated file — do not edit; regenerated with the SDK. -->

# AccessPolicies — operations

Accessor: `client.AccessPolicies` · Source: `src/AmazonIotSitewise/Api/AccessPolicies.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateAccessPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `CreateAccessPolicy(CreateAccessPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateAccessPolicyResponse`
- **Result**: `Task<ApiResult<CreateAccessPolicyResponse, CreateAccessPolicyError>> CreateAccessPolicyAsResult(CreateAccessPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateAccessPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [410] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateAccessPolicyRequest` | `src/AmazonIotSitewise/Requests/AccessPolicies/CreateAccessPolicyRequest.cs` |
| `AccessPoliciesRequest` | `src/AmazonIotSitewise/Models/AccessPoliciesRequest.cs` |
| `CreateAccessPolicyResponse` | `src/AmazonIotSitewise/Models/CreateAccessPolicyResponse.cs` |
| `CreateAccessPolicyError` | `src/AmazonIotSitewise/Errors/CreateAccessPolicyError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `LimitExceededException` | `src/AmazonIotSitewise/Models/LimitExceededException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### DeleteAccessPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteAccessPolicy(DeleteAccessPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccessPolicyId`
- **Query params (wire ← C#)**: `clientToken` ← `ClientToken`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteAccessPolicyError>> DeleteAccessPolicyAsResult(DeleteAccessPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteAccessPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAccessPolicyRequest` | `src/AmazonIotSitewise/Requests/AccessPolicies/DeleteAccessPolicyRequest.cs` |
| `DeleteAccessPolicyError` | `src/AmazonIotSitewise/Errors/DeleteAccessPolicyError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### DescribeAccessPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeAccessPolicy(DescribeAccessPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccessPolicyId`
- **Returns**: `DescribeAccessPolicyResponse`
- **Result**: `Task<ApiResult<DescribeAccessPolicyResponse, DescribeAccessPolicyError>> DescribeAccessPolicyAsResult(DescribeAccessPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeAccessPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeAccessPolicyRequest` | `src/AmazonIotSitewise/Requests/AccessPolicies/DescribeAccessPolicyRequest.cs` |
| `DescribeAccessPolicyResponse` | `src/AmazonIotSitewise/Models/DescribeAccessPolicyResponse.cs` |
| `DescribeAccessPolicyError` | `src/AmazonIotSitewise/Errors/DescribeAccessPolicyError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### ListAccessPolicies

- **Auth**: `options.Sigv4`
- **Signature**: `ListAccessPolicies(ListAccessPoliciesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `identityType` ← `IdentityType`, `identityId` ← `IdentityId`, `resourceType` ← `ResourceType`, `resourceId` ← `ResourceId`, `iamArn` ← `IamArn`, `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListAccessPoliciesResponse`
- **Result**: `Task<ApiResult<ListAccessPoliciesResponse, ListAccessPoliciesError>> ListAccessPoliciesAsResult(ListAccessPoliciesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListAccessPoliciesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAccessPoliciesRequest` | `src/AmazonIotSitewise/Requests/AccessPolicies/ListAccessPoliciesRequest.cs` |
| `IdentityType` | `src/AmazonIotSitewise/Models/Enums/IdentityType.cs` |
| `ResourceType` | `src/AmazonIotSitewise/Models/Enums/ResourceType.cs` |
| `ListAccessPoliciesResponse` | `src/AmazonIotSitewise/Models/ListAccessPoliciesResponse.cs` |
| `ListAccessPoliciesError` | `src/AmazonIotSitewise/Errors/ListAccessPoliciesError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

### UpdateAccessPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateAccessPolicy(UpdateAccessPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccessPolicyId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateAccessPolicyError>> UpdateAccessPolicyAsResult(UpdateAccessPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateAccessPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateAccessPolicyRequest` | `src/AmazonIotSitewise/Requests/AccessPolicies/UpdateAccessPolicyRequest.cs` |
| `AccessPoliciesRequestUpdateAccessPolicy` | `src/AmazonIotSitewise/Models/AccessPoliciesRequestUpdateAccessPolicy.cs` |
| `UpdateAccessPolicyError` | `src/AmazonIotSitewise/Errors/UpdateAccessPolicyError.cs` |
| `InvalidRequestException` | `src/AmazonIotSitewise/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotSitewise/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIotSitewise/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotSitewise/Models/InternalFailureException.cs` |

