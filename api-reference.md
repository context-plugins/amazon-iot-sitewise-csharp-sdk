# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and where an operation offers an `…AsResult` sibling, that sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AmazonIotSitewiseClient](src/AmazonIotSitewise/AmazonIotSitewiseClient.cs)

## AccessPolicies

> Source: [AccessPolicies](src/AmazonIotSitewise/Api/AccessPolicies.cs)

<details>
<summary><code>Task&lt;CreateAccessPolicyResponse&gt; CreateAccessPolicy(CreateAccessPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The IoT SiteWise Monitor feature will no longer be open to new customers starting November 7, 2025. If you would like to use the IoT SiteWise Monitor feature, sign up prior to that date. Existing customers can continue to use the service as normal. For more information, see IoT SiteWise Monitor availability change. Creates an access policy that grants the specified identity (IAM Identity Center user, IAM Identity Center group, or IAM user) access to the specified IoT SiteWise Monitor portal or project resource. Support for access policies that use an SSO Group as the identity is not supported at this time.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AccessPolicies.CreateAccessPolicy(new CreateAccessPolicyRequest());
    // TODO: Handle 'response' of type CreateAccessPolicyResponse
}
catch (ApiException<CreateAccessPolicyError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateAccessPolicyRequest](src/AmazonIotSitewise/Requests/AccessPolicies/CreateAccessPolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateAccessPolicyResponse](src/AmazonIotSitewise/Models/CreateAccessPolicyResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[CreateAccessPolicyError](src/AmazonIotSitewise/Errors/CreateAccessPolicyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteAccessPolicy(DeleteAccessPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an access policy that grants the specified identity access to the specified IoT SiteWise Monitor resource. You can use this operation to revoke access to an IoT SiteWise Monitor resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AccessPolicies.DeleteAccessPolicy(new DeleteAccessPolicyRequest
    {
        AccessPolicyId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteAccessPolicyError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAccessPolicyRequest](src/AmazonIotSitewise/Requests/AccessPolicies/DeleteAccessPolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[DeleteAccessPolicyError](src/AmazonIotSitewise/Errors/DeleteAccessPolicyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeAccessPolicyResponse&gt; DescribeAccessPolicy(DescribeAccessPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes an access policy, which specifies an identity's access to an IoT SiteWise Monitor portal or project.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AccessPolicies.DescribeAccessPolicy(new DescribeAccessPolicyRequest
    {
        AccessPolicyId = "some example string",
    });
    // TODO: Handle 'response' of type DescribeAccessPolicyResponse
}
catch (ApiException<DescribeAccessPolicyError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeAccessPolicyRequest](src/AmazonIotSitewise/Requests/AccessPolicies/DescribeAccessPolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeAccessPolicyResponse](src/AmazonIotSitewise/Models/DescribeAccessPolicyResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[DescribeAccessPolicyError](src/AmazonIotSitewise/Errors/DescribeAccessPolicyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListAccessPoliciesResponse&gt; ListAccessPolicies(ListAccessPoliciesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a paginated list of access policies for an identity (an IAM Identity Center user, an IAM Identity Center group, or an IAM user) or an IoT SiteWise Monitor resource (a portal or project).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AccessPolicies.ListAccessPolicies(new ListAccessPoliciesRequest());
    // TODO: Handle 'response' of type ListAccessPoliciesResponse
}
catch (ApiException<ListAccessPoliciesError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAccessPoliciesRequest](src/AmazonIotSitewise/Requests/AccessPolicies/ListAccessPoliciesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAccessPoliciesResponse](src/AmazonIotSitewise/Models/ListAccessPoliciesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[ListAccessPoliciesError](src/AmazonIotSitewise/Errors/ListAccessPoliciesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateAccessPolicy(UpdateAccessPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The IoT SiteWise Monitor feature will no longer be open to new customers starting November 7, 2025. If you would like to use the IoT SiteWise Monitor feature, sign up prior to that date. Existing customers can continue to use the service as normal. For more information, see IoT SiteWise Monitor availability change. Updates an existing access policy that specifies an identity's access to an IoT SiteWise Monitor portal or project resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AccessPolicies.UpdateAccessPolicy(new UpdateAccessPolicyRequest
    {
        AccessPolicyId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateAccessPolicyError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateAccessPolicyRequest](src/AmazonIotSitewise/Requests/AccessPolicies/UpdateAccessPolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[UpdateAccessPolicyError](src/AmazonIotSitewise/Errors/UpdateAccessPolicyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Actions

> Source: [Actions](src/AmazonIotSitewise/Api/Actions.cs)

<details>
<summary><code>Task&lt;DescribeActionResponse&gt; DescribeAction(DescribeActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about an action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Actions.DescribeAction(new DescribeActionRequest { ActionId = "some example string" });
    // TODO: Handle 'response' of type DescribeActionResponse
}
catch (ApiException<DescribeActionError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeActionRequest](src/AmazonIotSitewise/Requests/Actions/DescribeActionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeActionResponse](src/AmazonIotSitewise/Models/DescribeActionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[DescribeActionError](src/AmazonIotSitewise/Errors/DescribeActionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ExecuteActionResponse&gt; ExecuteAction(ExecuteActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Executes an action on a target resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Actions.ExecuteAction(new ExecuteActionRequest());
    // TODO: Handle 'response' of type ExecuteActionResponse
}
catch (ApiException<ExecuteActionError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ExecuteActionRequest](src/AmazonIotSitewise/Requests/Actions/ExecuteActionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ExecuteActionResponse](src/AmazonIotSitewise/Models/ExecuteActionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[ExecuteActionError](src/AmazonIotSitewise/Errors/ExecuteActionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListActionsResponse&gt; ListActions(ListActionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a paginated list of actions for a specific target resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Actions.ListActions(new ListActionsRequest
    {
        TargetResourceType = TargetResourceType.Asset,
        TargetResourceId = "some example string",
    });
    // TODO: Handle 'response' of type ListActionsResponse
}
catch (ApiException<ListActionsError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListActionsRequest](src/AmazonIotSitewise/Requests/Actions/ListActionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListActionsResponse](src/AmazonIotSitewise/Models/ListActionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[ListActionsError](src/AmazonIotSitewise/Errors/ListActionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Applications

> Source: [Applications](src/AmazonIotSitewise/Api/Applications.cs)

<details>
<summary><code>Task&lt;CreateApplicationResponse&gt; CreateApplication(CreateApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new application for the workspace and IdC application provided

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Applications.CreateApplication(new CreateApplicationRequest());
    // TODO: Handle 'response' of type CreateApplicationResponse
}
catch (ApiException<CreateApplicationError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateApplicationRequest](src/AmazonIotSitewise/Requests/Applications/CreateApplicationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateApplicationResponse](src/AmazonIotSitewise/Models/CreateApplicationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[CreateApplicationError](src/AmazonIotSitewise/Errors/CreateApplicationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteApplication(DeleteApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an application by ID

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Applications.DeleteApplication(new DeleteApplicationRequest
    {
        WorkspaceName = "some example string",
        Id = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteApplicationError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteApplicationRequest](src/AmazonIotSitewise/Requests/Applications/DeleteApplicationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[DeleteApplicationError](src/AmazonIotSitewise/Errors/DeleteApplicationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeApplicationResponse&gt; DescribeApplication(DescribeApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves Application details based on the ID

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Applications.DescribeApplication(new DescribeApplicationRequest
    {
        WorkspaceName = "some example string",
        Id = "some example string",
    });
    // TODO: Handle 'response' of type DescribeApplicationResponse
}
catch (ApiException<DescribeApplicationError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeApplicationRequest](src/AmazonIotSitewise/Requests/Applications/DescribeApplicationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeApplicationResponse](src/AmazonIotSitewise/Models/DescribeApplicationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[DescribeApplicationError](src/AmazonIotSitewise/Errors/DescribeApplicationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListApplicationsResponse&gt; ListApplications(ListApplicationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a paginated list of existing applications

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Applications.ListApplications(new ListApplicationsRequest());
    // TODO: Handle 'response' of type ListApplicationsResponse
}
catch (ApiException<ListApplicationsError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListApplicationsRequest](src/AmazonIotSitewise/Requests/Applications/ListApplicationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListApplicationsResponse](src/AmazonIotSitewise/Models/ListApplicationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[ListApplicationsError](src/AmazonIotSitewise/Errors/ListApplicationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## AssetModelInterfaceRelationship

> Source: [AssetModelInterfaceRelationship](src/AmazonIotSitewise/Api/AssetModelInterfaceRelationship.cs)

<details>
<summary><code>Task&lt;DeleteAssetModelInterfaceRelationshipResponse&gt; DeleteAssetModelInterfaceRelationship(DeleteAssetModelInterfaceRelationshipRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an interface relationship between an asset model and an interface asset model.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AssetModelInterfaceRelationship.DeleteAssetModelInterfaceRelationship(
        new DeleteAssetModelInterfaceRelationshipRequest
        {
            AssetModelId = "some example string",
            InterfaceAssetModelId = "some example string",
        });
    // TODO: Handle 'response' of type DeleteAssetModelInterfaceRelationshipResponse
}
catch (ApiException<DeleteAssetModelInterfaceRelationshipError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAssetModelInterfaceRelationshipRequest](src/AmazonIotSitewise/Requests/AssetModelInterfaceRelationship/DeleteAssetModelInterfaceRelationshipRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteAssetModelInterfaceRelationshipResponse](src/AmazonIotSitewise/Models/DeleteAssetModelInterfaceRelationshipResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[DeleteAssetModelInterfaceRelationshipError](src/AmazonIotSitewise/Errors/DeleteAssetModelInterfaceRelationshipError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeAssetModelInterfaceRelationshipResponse&gt; DescribeAssetModelInterfaceRelationship(DescribeAssetModelInterfaceRelationshipRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about an interface relationship between an asset model and an interface asset model.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AssetModelInterfaceRelationship.DescribeAssetModelInterfaceRelationship(
        new DescribeAssetModelInterfaceRelationshipRequest
        {
            AssetModelId = "some example string",
            InterfaceAssetModelId = "some example string",
        });
    // TODO: Handle 'response' of type DescribeAssetModelInterfaceRelationshipResponse
}
catch (ApiException<DescribeAssetModelInterfaceRelationshipError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeAssetModelInterfaceRelationshipRequest](src/AmazonIotSitewise/Requests/AssetModelInterfaceRelationship/DescribeAssetModelInterfaceRelationshipRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeAssetModelInterfaceRelationshipResponse](src/AmazonIotSitewise/Models/DescribeAssetModelInterfaceRelationshipResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[DescribeAssetModelInterfaceRelationshipError](src/AmazonIotSitewise/Errors/DescribeAssetModelInterfaceRelationshipError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PutAssetModelInterfaceRelationshipResponse&gt; PutAssetModelInterfaceRelationship(PutAssetModelInterfaceRelationshipRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates or updates an interface relationship between an asset model and an interface asset model. This operation applies an interface to an asset model.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AssetModelInterfaceRelationship.PutAssetModelInterfaceRelationship(
        new PutAssetModelInterfaceRelationshipRequest
        {
            AssetModelId = "some example string",
            InterfaceAssetModelId = "some example string",
        });
    // TODO: Handle 'response' of type PutAssetModelInterfaceRelationshipResponse
}
catch (ApiException<PutAssetModelInterfaceRelationshipError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutAssetModelInterfaceRelationshipRequest](src/AmazonIotSitewise/Requests/AssetModelInterfaceRelationship/PutAssetModelInterfaceRelationshipRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PutAssetModelInterfaceRelationshipResponse](src/AmazonIotSitewise/Models/PutAssetModelInterfaceRelationshipResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[PutAssetModelInterfaceRelationshipError](src/AmazonIotSitewise/Errors/PutAssetModelInterfaceRelationshipError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## AssetModels

> Source: [AssetModels](src/AmazonIotSitewise/Api/AssetModels.cs)

<details>
<summary><code>Task&lt;CreateAssetModelResponse&gt; CreateAssetModel(CreateAssetModelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an asset model from specified property and hierarchy definitions. You create assets from asset models. With asset models, you can easily create assets of the same type that have standardized definitions. Each asset created from a model inherits the asset model's property and hierarchy definitions. For more information, see Defining asset models in the IoT SiteWise User Guide. You can create three types of asset models, ASSET_MODEL, COMPONENT_MODEL, or an INTERFACE. ASSET_MODEL – (default) An asset model that you can use to create assets. Can't be included as a component in another asset model. COMPONENT_MODEL – A reusable component that you can include in the composite models of other asset models. You can't create assets directly from this type of asset model. INTERFACE – An interface is a type of model that defines a standard structure that can be applied to different asset models.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AssetModels.CreateAssetModel(new CreateAssetModelRequest());
    // TODO: Handle 'response' of type CreateAssetModelResponse
}
catch (ApiException<CreateAssetModelError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateAssetModelRequest](src/AmazonIotSitewise/Requests/AssetModels/CreateAssetModelRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateAssetModelResponse](src/AmazonIotSitewise/Models/CreateAssetModelResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[CreateAssetModelError](src/AmazonIotSitewise/Errors/CreateAssetModelError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteAssetModelResponse&gt; DeleteAssetModel(DeleteAssetModelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an asset model. This action can't be undone. You must delete all assets created from an asset model before you can delete the model. Also, you can't delete an asset model if a parent asset model exists that contains a property formula expression that depends on the asset model that you want to delete. For more information, see Deleting assets and models in the IoT SiteWise User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AssetModels.DeleteAssetModel(new DeleteAssetModelRequest
    {
        AssetModelId = "some example string",
    });
    // TODO: Handle 'response' of type DeleteAssetModelResponse
}
catch (ApiException<DeleteAssetModelError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAssetModelRequest](src/AmazonIotSitewise/Requests/AssetModels/DeleteAssetModelRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteAssetModelResponse](src/AmazonIotSitewise/Models/DeleteAssetModelResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[DeleteAssetModelError](src/AmazonIotSitewise/Errors/DeleteAssetModelError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeAssetModelResponse&gt; DescribeAssetModel(DescribeAssetModelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about an asset model. This includes details about the asset model's properties, hierarchies, composite models, and any interface relationships if the asset model implements interfaces.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AssetModels.DescribeAssetModel(new DescribeAssetModelRequest
    {
        AssetModelId = "some example string",
    });
    // TODO: Handle 'response' of type DescribeAssetModelResponse
}
catch (ApiException<DescribeAssetModelError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeAssetModelRequest](src/AmazonIotSitewise/Requests/AssetModels/DescribeAssetModelRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeAssetModelResponse](src/AmazonIotSitewise/Models/DescribeAssetModelResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[DescribeAssetModelError](src/AmazonIotSitewise/Errors/DescribeAssetModelError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListAssetModelPropertiesResponse&gt; ListAssetModelProperties(ListAssetModelPropertiesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a paginated list of properties associated with an asset model. If you update properties associated with the model before you finish listing all the properties, you need to start all over again.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AssetModels.ListAssetModelProperties(new ListAssetModelPropertiesRequest
    {
        AssetModelId = "some example string",
    });
    // TODO: Handle 'response' of type ListAssetModelPropertiesResponse
}
catch (ApiException<ListAssetModelPropertiesError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAssetModelPropertiesRequest](src/AmazonIotSitewise/Requests/AssetModels/ListAssetModelPropertiesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAssetModelPropertiesResponse](src/AmazonIotSitewise/Models/ListAssetModelPropertiesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[ListAssetModelPropertiesError](src/AmazonIotSitewise/Errors/ListAssetModelPropertiesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListAssetModelsResponse&gt; ListAssetModels(ListAssetModelsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a paginated list of summaries of all asset models.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AssetModels.ListAssetModels(new ListAssetModelsRequest());
    // TODO: Handle 'response' of type ListAssetModelsResponse
}
catch (ApiException<ListAssetModelsError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAssetModelsRequest](src/AmazonIotSitewise/Requests/AssetModels/ListAssetModelsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAssetModelsResponse](src/AmazonIotSitewise/Models/ListAssetModelsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[ListAssetModelsError](src/AmazonIotSitewise/Errors/ListAssetModelsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListInterfaceRelationshipsResponse&gt; ListInterfaceRelationships(ListInterfaceRelationshipsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a paginated list of asset models that have a specific interface asset model applied to them.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AssetModels.ListInterfaceRelationships(new ListInterfaceRelationshipsRequest
    {
        InterfaceAssetModelId = "some example string",
    });
    // TODO: Handle 'response' of type ListInterfaceRelationshipsResponse
}
catch (ApiException<ListInterfaceRelationshipsError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListInterfaceRelationshipsRequest](src/AmazonIotSitewise/Requests/AssetModels/ListInterfaceRelationshipsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListInterfaceRelationshipsResponse](src/AmazonIotSitewise/Models/ListInterfaceRelationshipsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[ListInterfaceRelationshipsError](src/AmazonIotSitewise/Errors/ListInterfaceRelationshipsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateAssetModelResponse&gt; UpdateAssetModel(UpdateAssetModelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an asset model and all of the assets that were created from the model. Each asset created from the model inherits the updated asset model's property and hierarchy definitions. For more information, see Updating assets and models in the IoT SiteWise User Guide. If you remove a property from an asset model, IoT SiteWise deletes all previous data for that property. You can’t change the type or data type of an existing property. To replace an existing asset model property with a new one with the same name, do the following: Submit an UpdateAssetModel request with the entire existing property removed. Submit a second UpdateAssetModel request that includes the new property. The new asset property will have the same name as the previous one and IoT SiteWise will generate a new unique id.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AssetModels.UpdateAssetModel(new UpdateAssetModelRequest
    {
        AssetModelId = "some example string",
    });
    // TODO: Handle 'response' of type UpdateAssetModelResponse
}
catch (ApiException<UpdateAssetModelError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateAssetModelRequest](src/AmazonIotSitewise/Requests/AssetModels/UpdateAssetModelRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateAssetModelResponse](src/AmazonIotSitewise/Models/UpdateAssetModelResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[UpdateAssetModelError](src/AmazonIotSitewise/Errors/UpdateAssetModelError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Assets

> Source: [Assets](src/AmazonIotSitewise/Api/Assets.cs)

<details>
<summary><code>Task&lt;string&gt; AssociateAssets(AssociateAssetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Associates a child asset with the given parent asset through a hierarchy defined in the parent asset's model. For more information, see Associating assets in the IoT SiteWise User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Assets.AssociateAssets(new AssociateAssetsRequest { AssetId = "some example string" });
    // TODO: Handle 'response' of type string
}
catch (ApiException<AssociateAssetsError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AssociateAssetsRequest](src/AmazonIotSitewise/Requests/Assets/AssociateAssetsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[AssociateAssetsError](src/AmazonIotSitewise/Errors/AssociateAssetsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;BatchAssociateProjectAssetsResponse&gt; BatchAssociateProjectAssets(BatchAssociateProjectAssetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The IoT SiteWise Monitor feature will no longer be open to new customers starting November 7, 2025. If you would like to use the IoT SiteWise Monitor feature, sign up prior to that date. Existing customers can continue to use the service as normal. For more information, see IoT SiteWise Monitor availability change. Associates a group (batch) of assets with an IoT SiteWise Monitor project.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Assets.BatchAssociateProjectAssets(new BatchAssociateProjectAssetsRequest
    {
        ProjectId = "some example string",
    });
    // TODO: Handle 'response' of type BatchAssociateProjectAssetsResponse
}
catch (ApiException<BatchAssociateProjectAssetsError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchAssociateProjectAssetsRequest](src/AmazonIotSitewise/Requests/Assets/BatchAssociateProjectAssetsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchAssociateProjectAssetsResponse](src/AmazonIotSitewise/Models/BatchAssociateProjectAssetsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[BatchAssociateProjectAssetsError](src/AmazonIotSitewise/Errors/BatchAssociateProjectAssetsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;BatchDisassociateProjectAssetsResponse&gt; BatchDisassociateProjectAssets(BatchDisassociateProjectAssetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disassociates a group (batch) of assets from an IoT SiteWise Monitor project.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Assets.BatchDisassociateProjectAssets(new BatchDisassociateProjectAssetsRequest
    {
        ProjectId = "some example string",
    });
    // TODO: Handle 'response' of type BatchDisassociateProjectAssetsResponse
}
catch (ApiException<BatchDisassociateProjectAssetsError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchDisassociateProjectAssetsRequest](src/AmazonIotSitewise/Requests/Assets/BatchDisassociateProjectAssetsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchDisassociateProjectAssetsResponse](src/AmazonIotSitewise/Models/BatchDisassociateProjectAssetsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[BatchDisassociateProjectAssetsError](src/AmazonIotSitewise/Errors/BatchDisassociateProjectAssetsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateAssetResponse&gt; CreateAsset(CreateAssetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an asset from an existing asset model. For more information, see Creating assets in the IoT SiteWise User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Assets.CreateAsset(new CreateAssetRequest());
    // TODO: Handle 'response' of type CreateAssetResponse
}
catch (ApiException<CreateAssetError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateAssetRequest](src/AmazonIotSitewise/Requests/Assets/CreateAssetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateAssetResponse](src/AmazonIotSitewise/Models/CreateAssetResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[CreateAssetError](src/AmazonIotSitewise/Errors/CreateAssetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteAssetResponse&gt; DeleteAsset(DeleteAssetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an asset. This action can't be undone. For more information, see Deleting assets and models in the IoT SiteWise User Guide. You can't delete an asset that's associated to another asset. For more information, see DisassociateAssets.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Assets.DeleteAsset(new DeleteAssetRequest { AssetId = "some example string" });
    // TODO: Handle 'response' of type DeleteAssetResponse
}
catch (ApiException<DeleteAssetError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAssetRequest](src/AmazonIotSitewise/Requests/Assets/DeleteAssetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteAssetResponse](src/AmazonIotSitewise/Models/DeleteAssetResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[DeleteAssetError](src/AmazonIotSitewise/Errors/DeleteAssetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeAssetResponse&gt; DescribeAsset(DescribeAssetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about an asset.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Assets.DescribeAsset(new DescribeAssetRequest { AssetId = "some example string" });
    // TODO: Handle 'response' of type DescribeAssetResponse
}
catch (ApiException<DescribeAssetError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeAssetRequest](src/AmazonIotSitewise/Requests/Assets/DescribeAssetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeAssetResponse](src/AmazonIotSitewise/Models/DescribeAssetResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[DescribeAssetError](src/AmazonIotSitewise/Errors/DescribeAssetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeAssetPropertyResponse&gt; DescribeAssetProperty(DescribeAssetPropertyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about an asset property. When you call this operation for an attribute property, this response includes the default attribute value that you define in the asset model. If you update the default value in the model, this operation's response includes the new default value. This operation doesn't return the value of the asset property. To get the value of an asset property, use GetAssetPropertyValue.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Assets.DescribeAssetProperty(new DescribeAssetPropertyRequest
    {
        AssetId = "some example string",
        PropertyId = "some example string",
    });
    // TODO: Handle 'response' of type DescribeAssetPropertyResponse
}
catch (ApiException<DescribeAssetPropertyError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeAssetPropertyRequest](src/AmazonIotSitewise/Requests/Assets/DescribeAssetPropertyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeAssetPropertyResponse](src/AmazonIotSitewise/Models/DescribeAssetPropertyResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[DescribeAssetPropertyError](src/AmazonIotSitewise/Errors/DescribeAssetPropertyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; DisassociateAssets(DisassociateAssetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disassociates a child asset from the given parent asset through a hierarchy defined in the parent asset's model.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Assets.DisassociateAssets(new DisassociateAssetsRequest
    {
        AssetId = "some example string",
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<DisassociateAssetsError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisassociateAssetsRequest](src/AmazonIotSitewise/Requests/Assets/DisassociateAssetsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[DisassociateAssetsError](src/AmazonIotSitewise/Errors/DisassociateAssetsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListAssetPropertiesResponse&gt; ListAssetProperties(ListAssetPropertiesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a paginated list of properties associated with an asset. If you update properties associated with the model before you finish listing all the properties, you need to start all over again.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Assets.ListAssetProperties(new ListAssetPropertiesRequest
    {
        AssetId = "some example string",
    });
    // TODO: Handle 'response' of type ListAssetPropertiesResponse
}
catch (ApiException<ListAssetPropertiesError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAssetPropertiesRequest](src/AmazonIotSitewise/Requests/Assets/ListAssetPropertiesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAssetPropertiesResponse](src/AmazonIotSitewise/Models/ListAssetPropertiesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[ListAssetPropertiesError](src/AmazonIotSitewise/Errors/ListAssetPropertiesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListAssetRelationshipsResponse&gt; ListAssetRelationships(ListAssetRelationshipsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a paginated list of asset relationships for an asset. You can use this operation to identify an asset's root asset and all associated assets between that asset and its root.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Assets.ListAssetRelationships(new ListAssetRelationshipsRequest
    {
        AssetId = "some example string",
        TraversalType = TraversalType.PathToRoot,
    });
    // TODO: Handle 'response' of type ListAssetRelationshipsResponse
}
catch (ApiException<ListAssetRelationshipsError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAssetRelationshipsRequest](src/AmazonIotSitewise/Requests/Assets/ListAssetRelationshipsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAssetRelationshipsResponse](src/AmazonIotSitewise/Models/ListAssetRelationshipsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[ListAssetRelationshipsError](src/AmazonIotSitewise/Errors/ListAssetRelationshipsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListAssetsResponse&gt; ListAssets(ListAssetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a paginated list of asset summaries. You can use this operation to do the following: List assets based on a specific asset model. List top-level assets. You can't use this operation to list all assets. To retrieve summaries for all of your assets, use ListAssetModels to get all of your asset model IDs. Then, use ListAssets to get all assets for each asset model.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Assets.ListAssets(new ListAssetsRequest());
    // TODO: Handle 'response' of type ListAssetsResponse
}
catch (ApiException<ListAssetsError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAssetsRequest](src/AmazonIotSitewise/Requests/Assets/ListAssetsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAssetsResponse](src/AmazonIotSitewise/Models/ListAssetsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[ListAssetsError](src/AmazonIotSitewise/Errors/ListAssetsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListAssociatedAssetsResponse&gt; ListAssociatedAssets(ListAssociatedAssetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a paginated list of associated assets. You can use this operation to do the following: CHILD - List all child assets associated to the asset. PARENT - List the asset's parent asset.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Assets.ListAssociatedAssets(new ListAssociatedAssetsRequest
    {
        AssetId = "some example string",
    });
    // TODO: Handle 'response' of type ListAssociatedAssetsResponse
}
catch (ApiException<ListAssociatedAssetsError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAssociatedAssetsRequest](src/AmazonIotSitewise/Requests/Assets/ListAssociatedAssetsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAssociatedAssetsResponse](src/AmazonIotSitewise/Models/ListAssociatedAssetsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[ListAssociatedAssetsError](src/AmazonIotSitewise/Errors/ListAssociatedAssetsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListProjectAssetsResponse&gt; ListProjectAssets(ListProjectAssetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a paginated list of assets associated with an IoT SiteWise Monitor project.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Assets.ListProjectAssets(new ListProjectAssetsRequest
    {
        ProjectId = "some example string",
    });
    // TODO: Handle 'response' of type ListProjectAssetsResponse
}
catch (ApiException<ListProjectAssetsError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListProjectAssetsRequest](src/AmazonIotSitewise/Requests/Assets/ListProjectAssetsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListProjectAssetsResponse](src/AmazonIotSitewise/Models/ListProjectAssetsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[ListProjectAssetsError](src/AmazonIotSitewise/Errors/ListProjectAssetsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateAssetResponse&gt; UpdateAsset(UpdateAssetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an asset's name. For more information, see Updating assets and models in the IoT SiteWise User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Assets.UpdateAsset(new UpdateAssetRequest { AssetId = "some example string" });
    // TODO: Handle 'response' of type UpdateAssetResponse
}
catch (ApiException<UpdateAssetError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateAssetRequest](src/AmazonIotSitewise/Requests/Assets/UpdateAssetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateAssetResponse](src/AmazonIotSitewise/Models/UpdateAssetResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[UpdateAssetError](src/AmazonIotSitewise/Errors/UpdateAssetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; UpdateAssetProperty(UpdateAssetPropertyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an asset property's alias and notification state. This operation overwrites the property's existing alias and notification state. To keep your existing property's alias or notification state, you must include the existing values in the UpdateAssetProperty request. For more information, see DescribeAssetProperty.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Assets.UpdateAssetProperty(new UpdateAssetPropertyRequest
    {
        AssetId = "some example string",
        PropertyId = "some example string",
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<UpdateAssetPropertyError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateAssetPropertyRequest](src/AmazonIotSitewise/Requests/Assets/UpdateAssetPropertyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[UpdateAssetPropertyError](src/AmazonIotSitewise/Errors/UpdateAssetPropertyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Cancel

> Source: [Cancel](src/AmazonIotSitewise/Api/Cancel.cs)

<details>
<summary><code>Task&lt;CancelEnrichmentJobResponse&gt; CancelEnrichmentJob(CancelEnrichmentJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Cancels a running or pending enrichment job. This is an idempotent operation—calling it multiple times with the same jobId is safe and returns the current status. Behavior Jobs in PENDING or RUNNING status transition to CANCELLED Jobs in RUNNING state may not be cancellable once they have progressed to certain processing stages Jobs already in terminal states (COMPLETED, FAILED, TIMED_OUT) cannot be cancelled; the operation returns a ConflictingOperationException Cancelling an already-CANCELLED job is a no-op and returns the current status (idempotent behavior) The API responds immediately after recording the cancellation Cleanup of job resources happens asynchronously in the background When to Cancel Cancel a job when: The job is taking longer than expected The job was created with incorrect parameters You no longer need the results Idempotency You can safely retry cancellation requests. Calling CancelEnrichmentJob multiple times for the same job returns the current status without error as long as the job is not in a terminal state other than CANCELLED.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Cancel.CancelEnrichmentJob(new CancelEnrichmentJobRequest
    {
        WorkspaceName = "some example string",
        JobId = "some example string",
    });
    // TODO: Handle 'response' of type CancelEnrichmentJobResponse
}
catch (ApiException<CancelEnrichmentJobError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CancelEnrichmentJobRequest](src/AmazonIotSitewise/Requests/Cancel/CancelEnrichmentJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CancelEnrichmentJobResponse](src/AmazonIotSitewise/Models/CancelEnrichmentJobResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[CancelEnrichmentJobError](src/AmazonIotSitewise/Errors/CancelEnrichmentJobError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CancelPipelineExecutionResponse&gt; CancelPipelineExecution(CancelPipelineExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Cancels a pipeline execution in the specified workspace. If the execution is not in a terminal state (such as NOT_STARTED or RUNNING), it transitions to CANCELLING and asynchronously to CANCELLED. This operation is idempotent: calling it on an execution that is already CANCELLING or CANCELLED returns success with the current state. Calling it on a terminal execution (SUCCEEDED or FAILED) returns a conflict error. You can optionally provide a reason; it is returned in the stateDetails field when you describe the execution.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Cancel.CancelPipelineExecution(new CancelPipelineExecutionRequest
    {
        WorkspaceName = "some example string",
        PipelineName = "some example string",
        PipelineExecutionId = "some example string",
    });
    // TODO: Handle 'response' of type CancelPipelineExecutionResponse
}
catch (ApiException<CancelPipelineExecutionError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CancelPipelineExecutionRequest](src/AmazonIotSitewise/Requests/Cancel/CancelPipelineExecutionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CancelPipelineExecutionResponse](src/AmazonIotSitewise/Models/CancelPipelineExecutionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[CancelPipelineExecutionError](src/AmazonIotSitewise/Errors/CancelPipelineExecutionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CancelQueryResponse&gt; CancelQuery(CancelQueryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Cancels a running query.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Cancel.CancelQuery(new CancelQueryRequest
    {
        WorkspaceName = "some example string",
        QueryId = "some example string",
    });
    // TODO: Handle 'response' of type CancelQueryResponse
}
catch (ApiException<CancelQueryError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CancelQueryRequest](src/AmazonIotSitewise/Requests/Cancel/CancelQueryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CancelQueryResponse](src/AmazonIotSitewise/Models/CancelQueryResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[CancelQueryError](src/AmazonIotSitewise/Errors/CancelQueryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## CompositeModels

> Source: [CompositeModels](src/AmazonIotSitewise/Api/CompositeModels.cs)

<details>
<summary><code>Task&lt;CreateAssetModelCompositeModelResponse&gt; CreateAssetModelCompositeModel(CreateAssetModelCompositeModelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a custom composite model from specified property and hierarchy definitions. There are two types of custom composite models, inline and component-model-based. Use component-model-based custom composite models to define standard, reusable components. A component-model-based custom composite model consists of a name, a description, and the ID of the component model it references. A component-model-based custom composite model has no properties of its own; its referenced component model provides its associated properties to any created assets. For more information, see Custom composite models (Components) in the IoT SiteWise User Guide. Use inline custom composite models to organize the properties of an asset model. The properties of inline custom composite models are local to the asset model where they are included and can't be used to create multiple assets. To create a component-model-based model, specify the composedAssetModelId of an existing asset model with assetModelType of COMPONENT_MODEL. To create an inline model, specify the assetModelCompositeModelProperties and don't include an composedAssetModelId.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CompositeModels.CreateAssetModelCompositeModel(new CreateAssetModelCompositeModelRequest
    {
        AssetModelId = "some example string",
    });
    // TODO: Handle 'response' of type CreateAssetModelCompositeModelResponse
}
catch (ApiException<CreateAssetModelCompositeModelError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateAssetModelCompositeModelRequest](src/AmazonIotSitewise/Requests/CompositeModels/CreateAssetModelCompositeModelRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateAssetModelCompositeModelResponse](src/AmazonIotSitewise/Models/CreateAssetModelCompositeModelResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[CreateAssetModelCompositeModelError](src/AmazonIotSitewise/Errors/CreateAssetModelCompositeModelError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteAssetModelCompositeModelResponse&gt; DeleteAssetModelCompositeModel(DeleteAssetModelCompositeModelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a composite model. This action can't be undone. You must delete all assets created from a composite model before you can delete the model. Also, you can't delete a composite model if a parent asset model exists that contains a property formula expression that depends on the asset model that you want to delete. For more information, see Deleting assets and models in the IoT SiteWise User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CompositeModels.DeleteAssetModelCompositeModel(new DeleteAssetModelCompositeModelRequest
    {
        AssetModelId = "some example string",
        AssetModelCompositeModelId = "some example string",
    });
    // TODO: Handle 'response' of type DeleteAssetModelCompositeModelResponse
}
catch (ApiException<DeleteAssetModelCompositeModelError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAssetModelCompositeModelRequest](src/AmazonIotSitewise/Requests/CompositeModels/DeleteAssetModelCompositeModelRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteAssetModelCompositeModelResponse](src/AmazonIotSitewise/Models/DeleteAssetModelCompositeModelResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[DeleteAssetModelCompositeModelError](src/AmazonIotSitewise/Errors/DeleteAssetModelCompositeModelError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeAssetCompositeModelResponse&gt; DescribeAssetCompositeModel(DescribeAssetCompositeModelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about an asset composite model (also known as an asset component). An AssetCompositeModel is an instance of an AssetModelCompositeModel. If you want to see information about the model this is based on, call DescribeAssetModelCompositeModel.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CompositeModels.DescribeAssetCompositeModel(new DescribeAssetCompositeModelRequest
    {
        AssetId = "some example string",
        AssetCompositeModelId = "some example string",
    });
    // TODO: Handle 'response' of type DescribeAssetCompositeModelResponse
}
catch (ApiException<DescribeAssetCompositeModelError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeAssetCompositeModelRequest](src/AmazonIotSitewise/Requests/CompositeModels/DescribeAssetCompositeModelRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeAssetCompositeModelResponse](src/AmazonIotSitewise/Models/DescribeAssetCompositeModelResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[DescribeAssetCompositeModelError](src/AmazonIotSitewise/Errors/DescribeAssetCompositeModelError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeAssetModelCompositeModelResponse&gt; DescribeAssetModelCompositeModel(DescribeAssetModelCompositeModelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about an asset model composite model (also known as an asset model component). For more information, see Custom composite models (Components) in the IoT SiteWise User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CompositeModels.DescribeAssetModelCompositeModel(
        new DescribeAssetModelCompositeModelRequest
        {
            AssetModelId = "some example string",
            AssetModelCompositeModelId = "some example string",
        });
    // TODO: Handle 'response' of type DescribeAssetModelCompositeModelResponse
}
catch (ApiException<DescribeAssetModelCompositeModelError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeAssetModelCompositeModelRequest](src/AmazonIotSitewise/Requests/CompositeModels/DescribeAssetModelCompositeModelRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeAssetModelCompositeModelResponse](src/AmazonIotSitewise/Models/DescribeAssetModelCompositeModelResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[DescribeAssetModelCompositeModelError](src/AmazonIotSitewise/Errors/DescribeAssetModelCompositeModelError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListAssetModelCompositeModelsResponse&gt; ListAssetModelCompositeModels(ListAssetModelCompositeModelsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a paginated list of composite models associated with the asset model

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CompositeModels.ListAssetModelCompositeModels(new ListAssetModelCompositeModelsRequest
    {
        AssetModelId = "some example string",
    });
    // TODO: Handle 'response' of type ListAssetModelCompositeModelsResponse
}
catch (ApiException<ListAssetModelCompositeModelsError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAssetModelCompositeModelsRequest](src/AmazonIotSitewise/Requests/CompositeModels/ListAssetModelCompositeModelsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAssetModelCompositeModelsResponse](src/AmazonIotSitewise/Models/ListAssetModelCompositeModelsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[ListAssetModelCompositeModelsError](src/AmazonIotSitewise/Errors/ListAssetModelCompositeModelsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateAssetModelCompositeModelResponse&gt; UpdateAssetModelCompositeModel(UpdateAssetModelCompositeModelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a composite model and all of the assets that were created from the model. Each asset created from the model inherits the updated asset model's property and hierarchy definitions. For more information, see Updating assets and models in the IoT SiteWise User Guide. If you remove a property from a composite asset model, IoT SiteWise deletes all previous data for that property. You can’t change the type or data type of an existing property. To replace an existing composite asset model property with a new one with the same name, do the following: Submit an UpdateAssetModelCompositeModel request with the entire existing property removed. Submit a second UpdateAssetModelCompositeModel request that includes the new property. The new asset property will have the same name as the previous one and IoT SiteWise will generate a new unique id.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CompositeModels.UpdateAssetModelCompositeModel(new UpdateAssetModelCompositeModelRequest
    {
        AssetModelId = "some example string",
        AssetModelCompositeModelId = "some example string",
    });
    // TODO: Handle 'response' of type UpdateAssetModelCompositeModelResponse
}
catch (ApiException<UpdateAssetModelCompositeModelError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateAssetModelCompositeModelRequest](src/AmazonIotSitewise/Requests/CompositeModels/UpdateAssetModelCompositeModelRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateAssetModelCompositeModelResponse](src/AmazonIotSitewise/Models/UpdateAssetModelCompositeModelResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[UpdateAssetModelCompositeModelError](src/AmazonIotSitewise/Errors/UpdateAssetModelCompositeModelError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ComputationModels

> Source: [ComputationModels](src/AmazonIotSitewise/Api/ComputationModels.cs)

<details>
<summary><code>Task&lt;CreateComputationModelResponse&gt; CreateComputationModel(CreateComputationModelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a computation model with a configuration and data binding.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ComputationModels.CreateComputationModel(new CreateComputationModelRequest());
    // TODO: Handle 'response' of type CreateComputationModelResponse
}
catch (ApiException<CreateComputationModelError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateComputationModelRequest](src/AmazonIotSitewise/Requests/ComputationModels/CreateComputationModelRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateComputationModelResponse](src/AmazonIotSitewise/Models/CreateComputationModelResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[CreateComputationModelError](src/AmazonIotSitewise/Errors/CreateComputationModelError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteComputationModelResponse&gt; DeleteComputationModel(DeleteComputationModelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a computation model. This action can't be undone.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ComputationModels.DeleteComputationModel(new DeleteComputationModelRequest
    {
        ComputationModelId = "some example string",
    });
    // TODO: Handle 'response' of type DeleteComputationModelResponse
}
catch (ApiException<DeleteComputationModelError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteComputationModelRequest](src/AmazonIotSitewise/Requests/ComputationModels/DeleteComputationModelRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteComputationModelResponse](src/AmazonIotSitewise/Models/DeleteComputationModelResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[DeleteComputationModelError](src/AmazonIotSitewise/Errors/DeleteComputationModelError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeComputationModelResponse&gt; DescribeComputationModel(DescribeComputationModelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about a computation model.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ComputationModels.DescribeComputationModel(new DescribeComputationModelRequest
    {
        ComputationModelId = "some example string",
    });
    // TODO: Handle 'response' of type DescribeComputationModelResponse
}
catch (ApiException<DescribeComputationModelError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeComputationModelRequest](src/AmazonIotSitewise/Requests/ComputationModels/DescribeComputationModelRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeComputationModelResponse](src/AmazonIotSitewise/Models/DescribeComputationModelResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[DescribeComputationModelError](src/AmazonIotSitewise/Errors/DescribeComputationModelError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListComputationModelDataBindingUsagesResponse&gt; ListComputationModelDataBindingUsages(ListComputationModelDataBindingUsagesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all data binding usages for computation models. This allows to identify where specific data bindings are being utilized across the computation models. This track dependencies between data sources and computation models.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ComputationModels.ListComputationModelDataBindingUsages(
        new ListComputationModelDataBindingUsagesRequest());
    // TODO: Handle 'response' of type ListComputationModelDataBindingUsagesResponse
}
catch (ApiException<ListComputationModelDataBindingUsagesError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListComputationModelDataBindingUsagesRequest](src/AmazonIotSitewise/Requests/ComputationModels/ListComputationModelDataBindingUsagesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListComputationModelDataBindingUsagesResponse](src/AmazonIotSitewise/Models/ListComputationModelDataBindingUsagesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[ListComputationModelDataBindingUsagesError](src/AmazonIotSitewise/Errors/ListComputationModelDataBindingUsagesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListComputationModelsResponse&gt; ListComputationModels(ListComputationModelsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a paginated list of summaries of all computation models.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ComputationModels.ListComputationModels(new ListComputationModelsRequest());
    // TODO: Handle 'response' of type ListComputationModelsResponse
}
catch (ApiException<ListComputationModelsError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListComputationModelsRequest](src/AmazonIotSitewise/Requests/ComputationModels/ListComputationModelsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListComputationModelsResponse](src/AmazonIotSitewise/Models/ListComputationModelsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[ListComputationModelsError](src/AmazonIotSitewise/Errors/ListComputationModelsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateComputationModelResponse&gt; UpdateComputationModel(UpdateComputationModelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the computation model.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ComputationModels.UpdateComputationModel(new UpdateComputationModelRequest
    {
        ComputationModelId = "some example string",
    });
    // TODO: Handle 'response' of type UpdateComputationModelResponse
}
catch (ApiException<UpdateComputationModelError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateComputationModelRequest](src/AmazonIotSitewise/Requests/ComputationModels/UpdateComputationModelRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateComputationModelResponse](src/AmazonIotSitewise/Models/UpdateComputationModelResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[UpdateComputationModelError](src/AmazonIotSitewise/Errors/UpdateComputationModelError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ConfigurationApi

> Source: [ConfigurationApi](src/AmazonIotSitewise/Api/ConfigurationApi.cs)

<details>
<summary><code>Task&lt;DescribeDefaultEncryptionConfigurationResponse&gt; DescribeDefaultEncryptionConfiguration(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about the default encryption configuration for the Amazon Web Services account in the default or specified Region. For more information, see Key management in the IoT SiteWise User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ConfigurationApi.DescribeDefaultEncryptionConfiguration();
    // TODO: Handle 'response' of type DescribeDefaultEncryptionConfigurationResponse
}
catch (ApiException<DescribeDefaultEncryptionConfigurationError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeDefaultEncryptionConfigurationResponse](src/AmazonIotSitewise/Models/DescribeDefaultEncryptionConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[DescribeDefaultEncryptionConfigurationError](src/AmazonIotSitewise/Errors/DescribeDefaultEncryptionConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeStorageConfigurationResponse&gt; DescribeStorageConfiguration(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about the storage configuration for IoT SiteWise.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ConfigurationApi.DescribeStorageConfiguration();
    // TODO: Handle 'response' of type DescribeStorageConfigurationResponse
}
catch (ApiException<DescribeStorageConfigurationError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeStorageConfigurationResponse](src/AmazonIotSitewise/Models/DescribeStorageConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[DescribeStorageConfigurationError](src/AmazonIotSitewise/Errors/DescribeStorageConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PutDefaultEncryptionConfigurationResponse&gt; PutDefaultEncryptionConfiguration(PutDefaultEncryptionConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sets the default encryption configuration for the Amazon Web Services account. For more information, see Key management in the IoT SiteWise User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ConfigurationApi.PutDefaultEncryptionConfiguration(
        new PutDefaultEncryptionConfigurationRequest());
    // TODO: Handle 'response' of type PutDefaultEncryptionConfigurationResponse
}
catch (ApiException<PutDefaultEncryptionConfigurationError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutDefaultEncryptionConfigurationRequest](src/AmazonIotSitewise/Requests/ConfigurationApi/PutDefaultEncryptionConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PutDefaultEncryptionConfigurationResponse](src/AmazonIotSitewise/Models/PutDefaultEncryptionConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[PutDefaultEncryptionConfigurationError](src/AmazonIotSitewise/Errors/PutDefaultEncryptionConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PutStorageConfigurationResponse&gt; PutStorageConfiguration(PutStorageConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Configures storage settings for IoT SiteWise.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ConfigurationApi.PutStorageConfiguration(new PutStorageConfigurationRequest());
    // TODO: Handle 'response' of type PutStorageConfigurationResponse
}
catch (ApiException<PutStorageConfigurationError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutStorageConfigurationRequest](src/AmazonIotSitewise/Requests/ConfigurationApi/PutStorageConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PutStorageConfigurationResponse](src/AmazonIotSitewise/Models/PutStorageConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[PutStorageConfigurationError](src/AmazonIotSitewise/Errors/PutStorageConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Dashboards

> Source: [Dashboards](src/AmazonIotSitewise/Api/Dashboards.cs)

<details>
<summary><code>Task&lt;CreateDashboardResponse&gt; CreateDashboard(CreateDashboardRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The IoT SiteWise Monitor feature will no longer be open to new customers starting November 7, 2025. If you would like to use the IoT SiteWise Monitor feature, sign up prior to that date. Existing customers can continue to use the service as normal. For more information, see IoT SiteWise Monitor availability change. Creates a dashboard in an IoT SiteWise Monitor project.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Dashboards.CreateDashboard(new CreateDashboardRequest());
    // TODO: Handle 'response' of type CreateDashboardResponse
}
catch (ApiException<CreateDashboardError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateDashboardRequest](src/AmazonIotSitewise/Requests/Dashboards/CreateDashboardRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateDashboardResponse](src/AmazonIotSitewise/Models/CreateDashboardResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[CreateDashboardError](src/AmazonIotSitewise/Errors/CreateDashboardError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteDashboard(DeleteDashboardRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a dashboard from IoT SiteWise Monitor.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Dashboards.DeleteDashboard(new DeleteDashboardRequest
    {
        DashboardId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteDashboardError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteDashboardRequest](src/AmazonIotSitewise/Requests/Dashboards/DeleteDashboardRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[DeleteDashboardError](src/AmazonIotSitewise/Errors/DeleteDashboardError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeDashboardResponse&gt; DescribeDashboard(DescribeDashboardRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about a dashboard.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Dashboards.DescribeDashboard(new DescribeDashboardRequest
    {
        DashboardId = "some example string",
    });
    // TODO: Handle 'response' of type DescribeDashboardResponse
}
catch (ApiException<DescribeDashboardError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeDashboardRequest](src/AmazonIotSitewise/Requests/Dashboards/DescribeDashboardRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeDashboardResponse](src/AmazonIotSitewise/Models/DescribeDashboardResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[DescribeDashboardError](src/AmazonIotSitewise/Errors/DescribeDashboardError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListDashboardsResponse&gt; ListDashboards(ListDashboardsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a paginated list of dashboards for an IoT SiteWise Monitor project.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Dashboards.ListDashboards(new ListDashboardsRequest
    {
        ProjectId = "some example string",
    });
    // TODO: Handle 'response' of type ListDashboardsResponse
}
catch (ApiException<ListDashboardsError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDashboardsRequest](src/AmazonIotSitewise/Requests/Dashboards/ListDashboardsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListDashboardsResponse](src/AmazonIotSitewise/Models/ListDashboardsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[ListDashboardsError](src/AmazonIotSitewise/Errors/ListDashboardsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateDashboard(UpdateDashboardRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The IoT SiteWise Monitor feature will no longer be open to new customers starting November 7, 2025. If you would like to use the IoT SiteWise Monitor feature, sign up prior to that date. Existing customers can continue to use the service as normal. For more information, see IoT SiteWise Monitor availability change. Updates an IoT SiteWise Monitor dashboard.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Dashboards.UpdateDashboard(new UpdateDashboardRequest
    {
        DashboardId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateDashboardError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateDashboardRequest](src/AmazonIotSitewise/Requests/Dashboards/UpdateDashboardRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[UpdateDashboardError](src/AmazonIotSitewise/Errors/UpdateDashboardError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## DataSegments

> Source: [DataSegments](src/AmazonIotSitewise/Api/DataSegments.cs)

<details>
<summary><code>Task&lt;BatchAssociateDataSegmentsToDatasetResponse&gt; BatchAssociateDataSegmentsToDataset(BatchAssociateDataSegmentsToDatasetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Associates a batch of data segments with a curated dataset. Data segments are time-bounded slices of time series data selected from source session datasets. Data segments that belong to the same time series can't overlap in time, regardless of which dataset they belong to.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DataSegments.BatchAssociateDataSegmentsToDataset(
        new BatchAssociateDataSegmentsToDatasetRequest { DatasetId = "some example string" });
    // TODO: Handle 'response' of type BatchAssociateDataSegmentsToDatasetResponse
}
catch (ApiException<BatchAssociateDataSegmentsToDatasetError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchAssociateDataSegmentsToDatasetRequest](src/AmazonIotSitewise/Requests/DataSegments/BatchAssociateDataSegmentsToDatasetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchAssociateDataSegmentsToDatasetResponse](src/AmazonIotSitewise/Models/BatchAssociateDataSegmentsToDatasetResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[BatchAssociateDataSegmentsToDatasetError](src/AmazonIotSitewise/Errors/BatchAssociateDataSegmentsToDatasetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;BatchDeleteDatasetDataSegmentsResponse&gt; BatchDeleteDatasetDataSegments(BatchDeleteDatasetDataSegmentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a batch of data segments from a session dataset. Deleting a data segment deletes the underlying time series data for the segment's time range.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DataSegments.BatchDeleteDatasetDataSegments(new BatchDeleteDatasetDataSegmentsRequest
    {
        DatasetId = "some example string",
    });
    // TODO: Handle 'response' of type BatchDeleteDatasetDataSegmentsResponse
}
catch (ApiException<BatchDeleteDatasetDataSegmentsError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchDeleteDatasetDataSegmentsRequest](src/AmazonIotSitewise/Requests/DataSegments/BatchDeleteDatasetDataSegmentsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchDeleteDatasetDataSegmentsResponse](src/AmazonIotSitewise/Models/BatchDeleteDatasetDataSegmentsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[BatchDeleteDatasetDataSegmentsError](src/AmazonIotSitewise/Errors/BatchDeleteDatasetDataSegmentsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;BatchDisassociateDataSegmentsFromDatasetResponse&gt; BatchDisassociateDataSegmentsFromDataset(BatchDisassociateDataSegmentsFromDatasetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disassociates a batch of data segments from a curated dataset. Disassociating a data segment doesn't delete the underlying data in the source session dataset.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DataSegments.BatchDisassociateDataSegmentsFromDataset(
        new BatchDisassociateDataSegmentsFromDatasetRequest { DatasetId = "some example string" });
    // TODO: Handle 'response' of type BatchDisassociateDataSegmentsFromDatasetResponse
}
catch (ApiException<BatchDisassociateDataSegmentsFromDatasetError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchDisassociateDataSegmentsFromDatasetRequest](src/AmazonIotSitewise/Requests/DataSegments/BatchDisassociateDataSegmentsFromDatasetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchDisassociateDataSegmentsFromDatasetResponse](src/AmazonIotSitewise/Models/BatchDisassociateDataSegmentsFromDatasetResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[BatchDisassociateDataSegmentsFromDatasetError](src/AmazonIotSitewise/Errors/BatchDisassociateDataSegmentsFromDatasetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListDatasetDataSegmentsResponse&gt; ListDatasetDataSegments(ListDatasetDataSegmentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a paginated list of data segments associated with a dataset. Use the nextToken parameter to retrieve additional results.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DataSegments.ListDatasetDataSegments(new ListDatasetDataSegmentsRequest
    {
        DatasetId = "some example string",
        WorkspaceName = "some example string",
    });
    // TODO: Handle 'response' of type ListDatasetDataSegmentsResponse
}
catch (ApiException<ListDatasetDataSegmentsError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDatasetDataSegmentsRequest](src/AmazonIotSitewise/Requests/DataSegments/ListDatasetDataSegmentsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListDatasetDataSegmentsResponse](src/AmazonIotSitewise/Models/ListDatasetDataSegmentsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[ListDatasetDataSegmentsError](src/AmazonIotSitewise/Errors/ListDatasetDataSegmentsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## DatasetExportJobs

> Source: [DatasetExportJobs](src/AmazonIotSitewise/Api/DatasetExportJobs.cs)

<details>
<summary><code>Task&lt;CreateDatasetExportJobResponse&gt; CreateDatasetExportJob(CreateDatasetExportJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts an asynchronous job that exports dataset and time-series data from a workspace to Amazon S3. The operation returns a jobId immediately; poll DescribeDatasetExportJob to track progress and ListDatasetExportJobs to enumerate a workspace's jobs.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DatasetExportJobs.CreateDatasetExportJob(new CreateDatasetExportJobRequest
    {
        WorkspaceName = "some example string",
    });
    // TODO: Handle 'response' of type CreateDatasetExportJobResponse
}
catch (ApiException<CreateDatasetExportJobError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateDatasetExportJobRequest](src/AmazonIotSitewise/Requests/DatasetExportJobs/CreateDatasetExportJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateDatasetExportJobResponse](src/AmazonIotSitewise/Models/CreateDatasetExportJobResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[CreateDatasetExportJobError](src/AmazonIotSitewise/Errors/CreateDatasetExportJobError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeDatasetExportJobResponse&gt; DescribeDatasetExportJob(DescribeDatasetExportJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about a dataset export job.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DatasetExportJobs.DescribeDatasetExportJob(new DescribeDatasetExportJobRequest
    {
        WorkspaceName = "some example string",
        JobId = "some example string",
    });
    // TODO: Handle 'response' of type DescribeDatasetExportJobResponse
}
catch (ApiException<DescribeDatasetExportJobError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeDatasetExportJobRequest](src/AmazonIotSitewise/Requests/DatasetExportJobs/DescribeDatasetExportJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeDatasetExportJobResponse](src/AmazonIotSitewise/Models/DescribeDatasetExportJobResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[DescribeDatasetExportJobError](src/AmazonIotSitewise/Errors/DescribeDatasetExportJobError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListDatasetExportJobsResponse&gt; ListDatasetExportJobs(ListDatasetExportJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a paginated list of dataset export jobs for a workspace.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DatasetExportJobs.ListDatasetExportJobs(new ListDatasetExportJobsRequest
    {
        WorkspaceName = "some example string",
    });
    // TODO: Handle 'response' of type ListDatasetExportJobsResponse
}
catch (ApiException<ListDatasetExportJobsError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDatasetExportJobsRequest](src/AmazonIotSitewise/Requests/DatasetExportJobs/ListDatasetExportJobsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListDatasetExportJobsResponse](src/AmazonIotSitewise/Models/ListDatasetExportJobsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[ListDatasetExportJobsError](src/AmazonIotSitewise/Errors/ListDatasetExportJobsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Datasets

> Source: [Datasets](src/AmazonIotSitewise/Api/Datasets.cs)

<details>
<summary><code>Task&lt;CreateDatasetResponse&gt; CreateDataset(CreateDatasetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a dataset. Session and curated datasets are created in a workspace. A session dataset contains data segments of time series data, and a curated dataset curates data segments selected from source session datasets. A dataset that connects to an external datasource is created outside of a workspace.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Datasets.CreateDataset(new CreateDatasetRequest());
    // TODO: Handle 'response' of type CreateDatasetResponse
}
catch (ApiException<CreateDatasetError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateDatasetRequest](src/AmazonIotSitewise/Requests/Datasets/CreateDatasetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateDatasetResponse](src/AmazonIotSitewise/Models/CreateDatasetResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[CreateDatasetError](src/AmazonIotSitewise/Errors/CreateDatasetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteDatasetResponse&gt; DeleteDataset(DeleteDatasetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a dataset. This can't be undone. Deleting a session dataset also deletes the underlying time series data in the session. You can't delete a session dataset while a curated dataset references its data segments. First delete the curated dataset or disassociate the data segments. Deleting a curated dataset doesn't delete the underlying data in the source session datasets.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Datasets.DeleteDataset(new DeleteDatasetRequest { DatasetId = "some example string" });
    // TODO: Handle 'response' of type DeleteDatasetResponse
}
catch (ApiException<DeleteDatasetError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteDatasetRequest](src/AmazonIotSitewise/Requests/Datasets/DeleteDatasetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteDatasetResponse](src/AmazonIotSitewise/Models/DeleteDatasetResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[DeleteDatasetError](src/AmazonIotSitewise/Errors/DeleteDatasetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeDatasetResponse&gt; DescribeDataset(DescribeDatasetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about a dataset.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Datasets.DescribeDataset(new DescribeDatasetRequest
    {
        DatasetId = "some example string",
    });
    // TODO: Handle 'response' of type DescribeDatasetResponse
}
catch (ApiException<DescribeDatasetError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeDatasetRequest](src/AmazonIotSitewise/Requests/Datasets/DescribeDatasetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeDatasetResponse](src/AmazonIotSitewise/Models/DescribeDatasetResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[DescribeDatasetError](src/AmazonIotSitewise/Errors/DescribeDatasetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListDatasetsResponse&gt; ListDatasets(ListDatasetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a paginated list of datasets for a specific target resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Datasets.ListDatasets(new ListDatasetsRequest
    {
        SourceType = SourceTypeListDatasets.Kendra,
    });
    // TODO: Handle 'response' of type ListDatasetsResponse
}
catch (ApiException<ListDatasetsError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDatasetsRequest](src/AmazonIotSitewise/Requests/Datasets/ListDatasetsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListDatasetsResponse](src/AmazonIotSitewise/Models/ListDatasetsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[ListDatasetsError](src/AmazonIotSitewise/Errors/ListDatasetsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateDatasetResponse&gt; UpdateDataset(UpdateDatasetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a dataset.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Datasets.UpdateDataset(new UpdateDatasetRequest { DatasetId = "some example string" });
    // TODO: Handle 'response' of type UpdateDatasetResponse
}
catch (ApiException<UpdateDatasetError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateDatasetRequest](src/AmazonIotSitewise/Requests/Datasets/UpdateDatasetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateDatasetResponse](src/AmazonIotSitewise/Models/UpdateDatasetResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[UpdateDatasetError](src/AmazonIotSitewise/Errors/UpdateDatasetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## EnrichmentJobs

> Source: [EnrichmentJobs](src/AmazonIotSitewise/Api/EnrichmentJobs.cs)

<details>
<summary><code>Task&lt;CreateEnrichmentJobResponse&gt; CreateEnrichmentJob(CreateEnrichmentJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an asynchronous enrichment job to analyze time-series sensor data. The operation returns immediately with job details while processing continues in the background. Idempotency Include a clientToken to make the operation idempotent. If you submit the same request with the same token within the idempotency window, you receive the original job details without creating a duplicate. Prerequisites Before creating a job, ensure: The workspace is in ACTIVE state (not being deleted) You have IAM permissions for the workspace, dataset, and time-series resources You have KMS Decrypt permission on the workspace's customer-managed encryption key No duplicate job (same workspace, dataset, property, and job type) is currently running Workflow Submit the job with configuration specifying which video data to analyze and the time range Capture the jobId from the response Use DescribeEnrichmentJob to monitor progress and check job status When status reaches a terminal state (COMPLETED, FAILED, TIMED_OUT, CANCELLED), check results For COMPLETED jobs, query IoT SiteWise for semantic search on video events Error Handling ConflictingOperationException: A duplicate job is already running for the s

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.EnrichmentJobs.CreateEnrichmentJob(new CreateEnrichmentJobRequest
    {
        WorkspaceName = "some example string",
    });
    // TODO: Handle 'response' of type CreateEnrichmentJobResponse
}
catch (ApiException<CreateEnrichmentJobError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateEnrichmentJobRequest](src/AmazonIotSitewise/Requests/EnrichmentJobs/CreateEnrichmentJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateEnrichmentJobResponse](src/AmazonIotSitewise/Models/CreateEnrichmentJobResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[CreateEnrichmentJobError](src/AmazonIotSitewise/Errors/CreateEnrichmentJobError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeEnrichmentJobResponse&gt; DescribeEnrichmentJob(DescribeEnrichmentJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves detailed information about a specific enrichment job, including its current status, configuration, and timestamps. Use Cases Monitor job progress by checking status updates with DescribeEnrichmentJob Retrieve the complete job configuration submitted during creation Debug failed jobs by examining the failureMessage field Track job lifecycle with creation, update, completion, and cancellation timestamps Status Monitoring Jobs progress through statuses: PENDING → RUNNING → terminal state Terminal states: COMPLETED: Job finished successfully; query IoT SiteWise for semantic search results FAILED: Job encountered an error; check failureMessage for details TIMED_OUT: Job exceeded maximum processing time CANCELLED: Job was cancelled via CancelEnrichmentJob Response Fields The response includes: Current job status and type Full job configuration as originally submitted Lifecycle timestamps (created, updated, completed, cancelled) Failure details if status is FAILED

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.EnrichmentJobs.DescribeEnrichmentJob(new DescribeEnrichmentJobRequest
    {
        WorkspaceName = "some example string",
        JobId = "some example string",
    });
    // TODO: Handle 'response' of type DescribeEnrichmentJobResponse
}
catch (ApiException<DescribeEnrichmentJobError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeEnrichmentJobRequest](src/AmazonIotSitewise/Requests/EnrichmentJobs/DescribeEnrichmentJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeEnrichmentJobResponse](src/AmazonIotSitewise/Models/DescribeEnrichmentJobResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[DescribeEnrichmentJobError](src/AmazonIotSitewise/Errors/DescribeEnrichmentJobError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListEnrichmentJobsResponse&gt; ListEnrichmentJobs(ListEnrichmentJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists enrichment jobs within a workspace with optional filtering and pagination. Results are ordered by createdAt timestamp descending (newest first). Filtering Combine filters to narrow results: datasetId: Filter by dataset propertyAlias OR timeSeriesId: Filter by time series (specify one, not both) status: Filter by job status (e.g., RUNNING to find active jobs) jobType: Filter by enrichment type (currently only EVENT_DETECTION) startDate and endDate: Filter by job creation time range Important Constraints You must specify either propertyAlias OR timeSeriesId, but not both Attempting to specify both results in an InvalidRequestException Date filters use ISO 8601 format startDate is exclusive, endDate is inclusive Pagination The operation returns up to maxResults jobs per page (default 50). If more results exist, the response includes a nextToken. Submit this token in a subsequent request to retrieve the next page. Common Use Cases Find all running jobs: Filter by status=RUNNING List recent jobs for a dataset: Filter by datasetId with optional date range Monitor jobs for a specific sensor: Filter by propertyAlias or timeSeriesId Track all event detection jobs: Filter by jobType=EV

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.EnrichmentJobs.ListEnrichmentJobs(new ListEnrichmentJobsRequest
    {
        WorkspaceName = "some example string",
    });
    // TODO: Handle 'response' of type ListEnrichmentJobsResponse
}
catch (ApiException<ListEnrichmentJobsError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListEnrichmentJobsRequest](src/AmazonIotSitewise/Requests/EnrichmentJobs/ListEnrichmentJobsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListEnrichmentJobsResponse](src/AmazonIotSitewise/Models/ListEnrichmentJobsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[ListEnrichmentJobsError](src/AmazonIotSitewise/Errors/ListEnrichmentJobsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Executions

> Source: [Executions](src/AmazonIotSitewise/Api/Executions.cs)

<details>
<summary><code>Task&lt;DescribeExecutionResponse&gt; DescribeExecution(DescribeExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about the execution.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Executions.DescribeExecution(new DescribeExecutionRequest
    {
        ExecutionId = "some example string",
    });
    // TODO: Handle 'response' of type DescribeExecutionResponse
}
catch (ApiException<DescribeExecutionError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeExecutionRequest](src/AmazonIotSitewise/Requests/Executions/DescribeExecutionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeExecutionResponse](src/AmazonIotSitewise/Models/DescribeExecutionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[DescribeExecutionError](src/AmazonIotSitewise/Errors/DescribeExecutionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribePipelineExecutionResponse&gt; DescribePipelineExecution(DescribePipelineExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves detailed information about a specific pipeline execution, including the overall execution status and the status of each individual compute node. Use this operation to monitor execution progress and inspect per-node results, environment variables, and error details.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Executions.DescribePipelineExecution(new DescribePipelineExecutionRequest
    {
        WorkspaceName = "some example string",
        PipelineName = "some example string",
        PipelineExecutionId = "some example string",
    });
    // TODO: Handle 'response' of type DescribePipelineExecutionResponse
}
catch (ApiException<DescribePipelineExecutionError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribePipelineExecutionRequest](src/AmazonIotSitewise/Requests/Executions/DescribePipelineExecutionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribePipelineExecutionResponse](src/AmazonIotSitewise/Models/DescribePipelineExecutionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[DescribePipelineExecutionError](src/AmazonIotSitewise/Errors/DescribePipelineExecutionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListExecutionsResponse&gt; ListExecutions(ListExecutionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a paginated list of summaries of all executions.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Executions.ListExecutions(new ListExecutionsRequest
    {
        TargetResourceType = TargetResourceType.Asset,
        TargetResourceId = "some example string",
    });
    // TODO: Handle 'response' of type ListExecutionsResponse
}
catch (ApiException<ListExecutionsError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListExecutionsRequest](src/AmazonIotSitewise/Requests/Executions/ListExecutionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListExecutionsResponse](src/AmazonIotSitewise/Models/ListExecutionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[ListExecutionsError](src/AmazonIotSitewise/Errors/ListExecutionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListPipelineExecutionsResponse&gt; ListPipelineExecutions(ListPipelineExecutionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists pipeline executions for a specific pipeline in a workspace. Supports filtering by state and time range. State can be combined with either startTime or endTime filters. Time range filters are grouped: use startTime filters (startTimeAfter, startTimeBefore) or endTime filters (endTimeAfter, endTimeBefore), but not both. Combining startTime and endTime filters returns an InvalidRequestException. Note: endTime filters only return executions in terminal states, as in-progress executions have no endTime.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Executions.ListPipelineExecutions(new ListPipelineExecutionsRequest
    {
        WorkspaceName = "some example string",
        PipelineName = "some example string",
    });
    // TODO: Handle 'response' of type ListPipelineExecutionsResponse
}
catch (ApiException<ListPipelineExecutionsError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListPipelineExecutionsRequest](src/AmazonIotSitewise/Requests/Executions/ListPipelineExecutionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListPipelineExecutionsResponse](src/AmazonIotSitewise/Models/ListPipelineExecutionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[ListPipelineExecutionsError](src/AmazonIotSitewise/Errors/ListPipelineExecutionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartPipelineExecutionResponse&gt; StartPipelineExecution(StartPipelineExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts execution of a pipeline in the specified workspace. Each compute node runs according to the DAG dependency order defined in the pipeline. Nodes without dependencies start immediately, while dependent nodes wait for all upstream nodes to complete successfully. You can provide runtime environment variable overrides that take the highest priority in the environment variable hierarchy, without modifying the pipeline definition.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Executions.StartPipelineExecution(new StartPipelineExecutionRequest
    {
        WorkspaceName = "some example string",
        PipelineName = "some example string",
    });
    // TODO: Handle 'response' of type StartPipelineExecutionResponse
}
catch (ApiException<StartPipelineExecutionError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartPipelineExecutionRequest](src/AmazonIotSitewise/Requests/Executions/StartPipelineExecutionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartPipelineExecutionResponse](src/AmazonIotSitewise/Models/StartPipelineExecutionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[StartPipelineExecutionError](src/AmazonIotSitewise/Errors/StartPipelineExecutionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Gateways

> Source: [Gateways](src/AmazonIotSitewise/Api/Gateways.cs)

<details>
<summary><code>Task&lt;CreateGatewayResponse&gt; CreateGateway(CreateGatewayRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a gateway, which is a virtual or edge device that delivers industrial data streams from local servers to IoT SiteWise. For more information, see Ingesting data using a gateway in the IoT SiteWise User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Gateways.CreateGateway(new CreateGatewayRequest());
    // TODO: Handle 'response' of type CreateGatewayResponse
}
catch (ApiException<CreateGatewayError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateGatewayRequest](src/AmazonIotSitewise/Requests/Gateways/CreateGatewayRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateGatewayResponse](src/AmazonIotSitewise/Models/CreateGatewayResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[CreateGatewayError](src/AmazonIotSitewise/Errors/CreateGatewayError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; DeleteGateway(DeleteGatewayRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a gateway from IoT SiteWise. When you delete a gateway, some of the gateway's files remain in your gateway's file system.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Gateways.DeleteGateway(new DeleteGatewayRequest { GatewayId = "some example string" });
    // TODO: Handle 'response' of type string
}
catch (ApiException<DeleteGatewayError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteGatewayRequest](src/AmazonIotSitewise/Requests/Gateways/DeleteGatewayRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[DeleteGatewayError](src/AmazonIotSitewise/Errors/DeleteGatewayError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeGatewayResponse&gt; DescribeGateway(DescribeGatewayRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about a gateway.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Gateways.DescribeGateway(new DescribeGatewayRequest
    {
        GatewayId = "some example string",
    });
    // TODO: Handle 'response' of type DescribeGatewayResponse
}
catch (ApiException<DescribeGatewayError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeGatewayRequest](src/AmazonIotSitewise/Requests/Gateways/DescribeGatewayRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeGatewayResponse](src/AmazonIotSitewise/Models/DescribeGatewayResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[DescribeGatewayError](src/AmazonIotSitewise/Errors/DescribeGatewayError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeGatewayCapabilityConfigurationResponse&gt; DescribeGatewayCapabilityConfiguration(DescribeGatewayCapabilityConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Each gateway capability defines data sources for a gateway. This is the namespace of the gateway capability. . The namespace follows the format service:capability:version, where: service - The service providing the capability, or iotsitewise. capability - The specific capability type. Options include: opcuacollector for the OPC UA data source collector, or publisher for data publisher capability. version - The version number of the capability. Option include 2 for Classic streams, V2 gateways, and 3 for MQTT-enabled, V3 gateways. After updating a capability configuration, the sync status becomes OUT_OF_SYNC until the gateway processes the configuration.Use DescribeGatewayCapabilityConfiguration to check the sync status and verify the configuration was applied. A gateway can have multiple capability configurations with different namespaces.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Gateways.DescribeGatewayCapabilityConfiguration(
        new DescribeGatewayCapabilityConfigurationRequest
        {
            GatewayId = "some example string",
            CapabilityNamespace = "some example string",
        });
    // TODO: Handle 'response' of type DescribeGatewayCapabilityConfigurationResponse
}
catch (ApiException<DescribeGatewayCapabilityConfigurationError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeGatewayCapabilityConfigurationRequest](src/AmazonIotSitewise/Requests/Gateways/DescribeGatewayCapabilityConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeGatewayCapabilityConfigurationResponse](src/AmazonIotSitewise/Models/DescribeGatewayCapabilityConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[DescribeGatewayCapabilityConfigurationError](src/AmazonIotSitewise/Errors/DescribeGatewayCapabilityConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListGatewaysResponse&gt; ListGateways(ListGatewaysRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a paginated list of gateways.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Gateways.ListGateways(new ListGatewaysRequest());
    // TODO: Handle 'response' of type ListGatewaysResponse
}
catch (ApiException<ListGatewaysError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListGatewaysRequest](src/AmazonIotSitewise/Requests/Gateways/ListGatewaysRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListGatewaysResponse](src/AmazonIotSitewise/Models/ListGatewaysResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[ListGatewaysError](src/AmazonIotSitewise/Errors/ListGatewaysError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; UpdateGateway(UpdateGatewayRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a gateway's name.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Gateways.UpdateGateway(new UpdateGatewayRequest { GatewayId = "some example string" });
    // TODO: Handle 'response' of type string
}
catch (ApiException<UpdateGatewayError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateGatewayRequest](src/AmazonIotSitewise/Requests/Gateways/UpdateGatewayRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[UpdateGatewayError](src/AmazonIotSitewise/Errors/UpdateGatewayError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateGatewayCapabilityConfigurationResponse&gt; UpdateGatewayCapabilityConfiguration(UpdateGatewayCapabilityConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a gateway capability configuration or defines a new capability configuration. Each gateway capability defines data sources for a gateway. Important workflow notes: Each gateway capability defines data sources for a gateway. This is the namespace of the gateway capability. . The namespace follows the format service:capability:version, where: service - The service providing the capability, or iotsitewise. capability - The specific capability type. Options include: opcuacollector for the OPC UA data source collector, or publisher for data publisher capability. version - The version number of the capability. Option include 2 for Classic streams, V2 gateways, and 3 for MQTT-enabled, V3 gateways. After updating a capability configuration, the sync status becomes OUT_OF_SYNC until the gateway processes the configuration.Use DescribeGatewayCapabilityConfiguration to check the sync status and verify the configuration was applied. A gateway can have multiple capability configurations with different namespaces.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Gateways.UpdateGatewayCapabilityConfiguration(
        new UpdateGatewayCapabilityConfigurationRequest { GatewayId = "some example string" });
    // TODO: Handle 'response' of type UpdateGatewayCapabilityConfigurationResponse
}
catch (ApiException<UpdateGatewayCapabilityConfigurationError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateGatewayCapabilityConfigurationRequest](src/AmazonIotSitewise/Requests/Gateways/UpdateGatewayCapabilityConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateGatewayCapabilityConfigurationResponse](src/AmazonIotSitewise/Models/UpdateGatewayCapabilityConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[UpdateGatewayCapabilityConfigurationError](src/AmazonIotSitewise/Errors/UpdateGatewayCapabilityConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Jobs

> Source: [Jobs](src/AmazonIotSitewise/Api/Jobs.cs)

<details>
<summary><code>Task&lt;CreateBulkImportJobResponse&gt; CreateBulkImportJob(CreateBulkImportJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Defines a job to ingest data to IoT SiteWise from Amazon S3. For more information, see Create a bulk import job (CLI) in the Amazon Simple Storage Service User Guide. Before you create a bulk import job that ingests data into time series outside of a workspace, you must enable IoT SiteWise warm tier or IoT SiteWise cold tier. For more information about how to configure storage settings, see PutStorageConfiguration. This requirement doesn't apply to bulk import jobs that ingest data into a session dataset in a workspace (jobs that specify a workspaceName and datasetId). Those jobs don't use IoT SiteWise warm or cold tier storage. Bulk import is designed to store historical data to IoT SiteWise. Newly ingested data in the hot tier triggers notifications and computations. After data moves from the hot tier to the warm or cold tier based on retention settings, it does not trigger computations or notifications. Data older than 7 days does not trigger computations or notifications.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Jobs.CreateBulkImportJob(new CreateBulkImportJobRequest());
    // TODO: Handle 'response' of type CreateBulkImportJobResponse
}
catch (ApiException<CreateBulkImportJobError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateBulkImportJobRequest](src/AmazonIotSitewise/Requests/Jobs/CreateBulkImportJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateBulkImportJobResponse](src/AmazonIotSitewise/Models/CreateBulkImportJobResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[CreateBulkImportJobError](src/AmazonIotSitewise/Errors/CreateBulkImportJobError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeBulkImportJobResponse&gt; DescribeBulkImportJob(DescribeBulkImportJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about a bulk import job request. For more information, see Describe a bulk import job (CLI) in the Amazon Simple Storage Service User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Jobs.DescribeBulkImportJob(new DescribeBulkImportJobRequest
    {
        JobId = "some example string",
    });
    // TODO: Handle 'response' of type DescribeBulkImportJobResponse
}
catch (ApiException<DescribeBulkImportJobError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeBulkImportJobRequest](src/AmazonIotSitewise/Requests/Jobs/DescribeBulkImportJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeBulkImportJobResponse](src/AmazonIotSitewise/Models/DescribeBulkImportJobResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[DescribeBulkImportJobError](src/AmazonIotSitewise/Errors/DescribeBulkImportJobError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListBulkImportJobsResponse&gt; ListBulkImportJobs(ListBulkImportJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a paginated list of bulk import job requests. For more information, see List bulk import jobs (CLI) in the IoT SiteWise User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Jobs.ListBulkImportJobs(new ListBulkImportJobsRequest());
    // TODO: Handle 'response' of type ListBulkImportJobsResponse
}
catch (ApiException<ListBulkImportJobsError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListBulkImportJobsRequest](src/AmazonIotSitewise/Requests/Jobs/ListBulkImportJobsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListBulkImportJobsResponse](src/AmazonIotSitewise/Models/ListBulkImportJobsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[ListBulkImportJobsError](src/AmazonIotSitewise/Errors/ListBulkImportJobsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## LoggingApi

> Source: [LoggingApi](src/AmazonIotSitewise/Api/LoggingApi.cs)

<details>
<summary><code>Task&lt;DescribeLoggingOptionsResponse&gt; DescribeLoggingOptions(DescribeLoggingOptionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the current IoT SiteWise logging options.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LoggingApi.DescribeLoggingOptions(new DescribeLoggingOptionsRequest());
    // TODO: Handle 'response' of type DescribeLoggingOptionsResponse
}
catch (ApiException<DescribeLoggingOptionsError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeLoggingOptionsRequest](src/AmazonIotSitewise/Requests/LoggingApi/DescribeLoggingOptionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeLoggingOptionsResponse](src/AmazonIotSitewise/Models/DescribeLoggingOptionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[DescribeLoggingOptionsError](src/AmazonIotSitewise/Errors/DescribeLoggingOptionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; PutLoggingOptions(PutLoggingOptionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sets logging options for IoT SiteWise.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LoggingApi.PutLoggingOptions(new PutLoggingOptionsRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<PutLoggingOptionsError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutLoggingOptionsRequest](src/AmazonIotSitewise/Requests/LoggingApi/PutLoggingOptionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[PutLoggingOptionsError](src/AmazonIotSitewise/Errors/PutLoggingOptionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Operations

> Source: [Operations](src/AmazonIotSitewise/Api/Operations.cs)

<details>
<summary><code>Task&lt;DescribeComputationModelExecutionSummaryResponse&gt; DescribeComputationModelExecutionSummary(DescribeComputationModelExecutionSummaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about the execution summary of a computation model.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.DescribeComputationModelExecutionSummary(
        new DescribeComputationModelExecutionSummaryRequest { ComputationModelId = "some example string" });
    // TODO: Handle 'response' of type DescribeComputationModelExecutionSummaryResponse
}
catch (ApiException<DescribeComputationModelExecutionSummaryError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeComputationModelExecutionSummaryRequest](src/AmazonIotSitewise/Requests/Operations/DescribeComputationModelExecutionSummaryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeComputationModelExecutionSummaryResponse](src/AmazonIotSitewise/Models/DescribeComputationModelExecutionSummaryResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[DescribeComputationModelExecutionSummaryError](src/AmazonIotSitewise/Errors/DescribeComputationModelExecutionSummaryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetCaptureDataResponse&gt; GetCaptureData(GetCaptureDataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves video data for a specific time range.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetCaptureData(new GetCaptureDataRequest
    {
        WorkspaceName = "some example string",
    });
    // TODO: Handle 'response' of type GetCaptureDataResponse
}
catch (ApiException<GetCaptureDataError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCaptureDataRequest](src/AmazonIotSitewise/Requests/Operations/GetCaptureDataRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetCaptureDataResponse](src/AmazonIotSitewise/Models/GetCaptureDataResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[GetCaptureDataError](src/AmazonIotSitewise/Errors/GetCaptureDataError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetQueryResultsResponse&gt; GetQueryResults(GetQueryResultsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the paginated results of a query. Returns empty rows if the query is not yet complete.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetQueryResults(new GetQueryResultsRequest
    {
        WorkspaceName = "some example string",
        QueryId = "some example string",
    });
    // TODO: Handle 'response' of type GetQueryResultsResponse
}
catch (ApiException<GetQueryResultsError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetQueryResultsRequest](src/AmazonIotSitewise/Requests/Operations/GetQueryResultsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetQueryResultsResponse](src/AmazonIotSitewise/Models/GetQueryResultsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[GetQueryResultsError](src/AmazonIotSitewise/Errors/GetQueryResultsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetSearchResultsResponse&gt; GetSearchResults(GetSearchResultsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the ranked results of a search, ordered by descending relevance score. Results are available only after the search has reached the SUCCEEDED status. Calling this on a search that exists but has not yet completed returns InvalidRequestException, while calling it on a search that does not exist returns ResourceNotFoundException. The response is paginated: when nextToken is present, pass it on a subsequent call to retrieve the next page.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetSearchResults(new GetSearchResultsRequest
    {
        SearchId = "some example string",
        WorkspaceName = "some example string",
    });
    // TODO: Handle 'response' of type GetSearchResultsResponse
}
catch (ApiException<GetSearchResultsError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSearchResultsRequest](src/AmazonIotSitewise/Requests/Operations/GetSearchResultsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetSearchResultsResponse](src/AmazonIotSitewise/Models/GetSearchResultsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[GetSearchResultsError](src/AmazonIotSitewise/Errors/GetSearchResultsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;InvokeAssistantResponse&gt; InvokeAssistant(InvokeAssistantRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Invokes SiteWise Assistant to start or continue a conversation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.InvokeAssistant(new InvokeAssistantRequest());
    // TODO: Handle 'response' of type InvokeAssistantResponse
}
catch (ApiException<InvokeAssistantError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[InvokeAssistantRequest](src/AmazonIotSitewise/Requests/Operations/InvokeAssistantRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[InvokeAssistantResponse](src/AmazonIotSitewise/Models/InvokeAssistantResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[InvokeAssistantError](src/AmazonIotSitewise/Errors/InvokeAssistantError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListAssetRelationshipsResponse&gt; ListAssetRelationships2(ListAssetRelationships2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a paginated list of asset relationships for an asset. You can use this operation to identify an asset's root asset and all associated assets between that asset and its root.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListAssetRelationships2(new ListAssetRelationships2Request
    {
        AssetId = "some example string",
        TraversalType = TraversalType.PathToRoot,
    });
    // TODO: Handle 'response' of type ListAssetRelationshipsResponse
}
catch (ApiException<ListAssetRelationships2Error> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAssetRelationships2Request](src/AmazonIotSitewise/Requests/Operations/ListAssetRelationships2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAssetRelationshipsResponse](src/AmazonIotSitewise/Models/ListAssetRelationshipsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[ListAssetRelationships2Error](src/AmazonIotSitewise/Errors/ListAssetRelationships2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListCompositionRelationshipsResponse&gt; ListCompositionRelationships(ListCompositionRelationshipsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a paginated list of composition relationships for an asset model of type COMPONENT_MODEL.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListCompositionRelationships(new ListCompositionRelationshipsRequest
    {
        AssetModelId = "some example string",
    });
    // TODO: Handle 'response' of type ListCompositionRelationshipsResponse
}
catch (ApiException<ListCompositionRelationshipsError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListCompositionRelationshipsRequest](src/AmazonIotSitewise/Requests/Operations/ListCompositionRelationshipsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListCompositionRelationshipsResponse](src/AmazonIotSitewise/Models/ListCompositionRelationshipsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[ListCompositionRelationshipsError](src/AmazonIotSitewise/Errors/ListCompositionRelationshipsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListComputationModelResolveToResourcesResponse&gt; ListComputationModelResolveToResources(ListComputationModelResolveToResourcesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all distinct resources that are resolved from the executed actions of the computation model.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListComputationModelResolveToResources(
        new ListComputationModelResolveToResourcesRequest { ComputationModelId = "some example string" });
    // TODO: Handle 'response' of type ListComputationModelResolveToResourcesResponse
}
catch (ApiException<ListComputationModelResolveToResourcesError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListComputationModelResolveToResourcesRequest](src/AmazonIotSitewise/Requests/Operations/ListComputationModelResolveToResourcesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListComputationModelResolveToResourcesResponse](src/AmazonIotSitewise/Models/ListComputationModelResolveToResourcesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[ListComputationModelResolveToResourcesError](src/AmazonIotSitewise/Errors/ListComputationModelResolveToResourcesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListDatasetDataSegmentRelationshipsResponse&gt; ListDatasetDataSegmentRelationships(ListDatasetDataSegmentRelationshipsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a paginated list of data segment relationships for a session dataset. Use this operation to find the curated datasets that reference data segments of the specified session dataset. Use the nextToken parameter to retrieve additional results.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListDatasetDataSegmentRelationships(
        new ListDatasetDataSegmentRelationshipsRequest
        {
            DatasetId = "some example string",
            WorkspaceName = "some example string",
        });
    // TODO: Handle 'response' of type ListDatasetDataSegmentRelationshipsResponse
}
catch (ApiException<ListDatasetDataSegmentRelationshipsError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDatasetDataSegmentRelationshipsRequest](src/AmazonIotSitewise/Requests/Operations/ListDatasetDataSegmentRelationshipsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListDatasetDataSegmentRelationshipsResponse](src/AmazonIotSitewise/Models/ListDatasetDataSegmentRelationshipsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[ListDatasetDataSegmentRelationshipsError](src/AmazonIotSitewise/Errors/ListDatasetDataSegmentRelationshipsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Pipelines

> Source: [Pipelines](src/AmazonIotSitewise/Api/Pipelines.cs)

<details>
<summary><code>Task&lt;CreatePipelineResponse&gt; CreatePipeline(CreatePipelineRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new pipeline in the specified workspace. A pipeline defines a directed acyclic graph (DAG) of compute nodes, where each node references a task and can declare dependencies on other nodes. Cyclic dependencies are not allowed. Nodes without dependencies run in parallel, while nodes with dependencies wait for all upstream nodes to complete successfully before starting. You can set environment variables at the pipeline level that are shared across all compute nodes, and override them at the individual compute node level.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Pipelines.CreatePipeline(new CreatePipelineRequest
    {
        WorkspaceName = "some example string",
    });
    // TODO: Handle 'response' of type CreatePipelineResponse
}
catch (ApiException<CreatePipelineError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreatePipelineRequest](src/AmazonIotSitewise/Requests/Pipelines/CreatePipelineRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreatePipelineResponse](src/AmazonIotSitewise/Models/CreatePipelineResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[CreatePipelineError](src/AmazonIotSitewise/Errors/CreatePipelineError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeletePipelineResponse&gt; DeletePipeline(DeletePipelineRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a pipeline from the specified workspace. A pipeline cannot be deleted if it has any active executions. Wait for all executions to complete before attempting to delete the pipeline, or use CancelPipelineExecution to stop a running execution.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Pipelines.DeletePipeline(new DeletePipelineRequest
    {
        WorkspaceName = "some example string",
        PipelineName = "some example string",
    });
    // TODO: Handle 'response' of type DeletePipelineResponse
}
catch (ApiException<DeletePipelineError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeletePipelineRequest](src/AmazonIotSitewise/Requests/Pipelines/DeletePipelineRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeletePipelineResponse](src/AmazonIotSitewise/Models/DeletePipelineResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[DeletePipelineError](src/AmazonIotSitewise/Errors/DeletePipelineError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribePipelineResponse&gt; DescribePipeline(DescribePipelineRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves detailed information about a specific pipeline in a workspace.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Pipelines.DescribePipeline(new DescribePipelineRequest
    {
        WorkspaceName = "some example string",
        PipelineName = "some example string",
    });
    // TODO: Handle 'response' of type DescribePipelineResponse
}
catch (ApiException<DescribePipelineError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribePipelineRequest](src/AmazonIotSitewise/Requests/Pipelines/DescribePipelineRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribePipelineResponse](src/AmazonIotSitewise/Models/DescribePipelineResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[DescribePipelineError](src/AmazonIotSitewise/Errors/DescribePipelineError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListPipelinesResponse&gt; ListPipelines(ListPipelinesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists pipelines in a workspace. To get complete details about a pipeline, use DescribePipeline.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Pipelines.ListPipelines(new ListPipelinesRequest
    {
        WorkspaceName = "some example string",
    });
    // TODO: Handle 'response' of type ListPipelinesResponse
}
catch (ApiException<ListPipelinesError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListPipelinesRequest](src/AmazonIotSitewise/Requests/Pipelines/ListPipelinesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListPipelinesResponse](src/AmazonIotSitewise/Models/ListPipelinesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[ListPipelinesError](src/AmazonIotSitewise/Errors/ListPipelinesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdatePipelineResponse&gt; UpdatePipeline(UpdatePipelineRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an existing pipeline in the specified workspace. Only the fields provided in the request are updated; fields not included in the request are preserved unchanged. You can update the pipeline description, environment variables, and the list of compute nodes independently.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Pipelines.UpdatePipeline(new UpdatePipelineRequest
    {
        WorkspaceName = "some example string",
        PipelineName = "some example string",
    });
    // TODO: Handle 'response' of type UpdatePipelineResponse
}
catch (ApiException<UpdatePipelineError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdatePipelineRequest](src/AmazonIotSitewise/Requests/Pipelines/UpdatePipelineRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdatePipelineResponse](src/AmazonIotSitewise/Models/UpdatePipelineResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[UpdatePipelineError](src/AmazonIotSitewise/Errors/UpdatePipelineError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Portals

> Source: [Portals](src/AmazonIotSitewise/Api/Portals.cs)

<details>
<summary><code>Task&lt;CreatePortalResponse&gt; CreatePortal(CreatePortalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The IoT SiteWise Monitor feature will no longer be open to new customers starting November 7, 2025. If you would like to use the IoT SiteWise Monitor feature, sign up prior to that date. Existing customers can continue to use the service as normal. For more information, see IoT SiteWise Monitor availability change. Creates a portal, which can contain projects and dashboards. IoT SiteWise Monitor uses IAM Identity Center or IAM to authenticate portal users and manage user permissions. Before you can sign in to a new portal, you must add at least one identity to that portal. For more information, see Adding or removing portal administrators in the IoT SiteWise User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Portals.CreatePortal(new CreatePortalRequest());
    // TODO: Handle 'response' of type CreatePortalResponse
}
catch (ApiException<CreatePortalError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreatePortalRequest](src/AmazonIotSitewise/Requests/Portals/CreatePortalRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreatePortalResponse](src/AmazonIotSitewise/Models/CreatePortalResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[CreatePortalError](src/AmazonIotSitewise/Errors/CreatePortalError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeletePortalResponse&gt; DeletePortal(DeletePortalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a portal from IoT SiteWise Monitor.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Portals.DeletePortal(new DeletePortalRequest { PortalId = "some example string" });
    // TODO: Handle 'response' of type DeletePortalResponse
}
catch (ApiException<DeletePortalError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeletePortalRequest](src/AmazonIotSitewise/Requests/Portals/DeletePortalRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeletePortalResponse](src/AmazonIotSitewise/Models/DeletePortalResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[DeletePortalError](src/AmazonIotSitewise/Errors/DeletePortalError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribePortalResponse&gt; DescribePortal(DescribePortalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about a portal.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Portals.DescribePortal(new DescribePortalRequest { PortalId = "some example string" });
    // TODO: Handle 'response' of type DescribePortalResponse
}
catch (ApiException<DescribePortalError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribePortalRequest](src/AmazonIotSitewise/Requests/Portals/DescribePortalRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribePortalResponse](src/AmazonIotSitewise/Models/DescribePortalResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[DescribePortalError](src/AmazonIotSitewise/Errors/DescribePortalError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListPortalsResponse&gt; ListPortals(ListPortalsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a paginated list of IoT SiteWise Monitor portals.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Portals.ListPortals(new ListPortalsRequest());
    // TODO: Handle 'response' of type ListPortalsResponse
}
catch (ApiException<ListPortalsError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListPortalsRequest](src/AmazonIotSitewise/Requests/Portals/ListPortalsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListPortalsResponse](src/AmazonIotSitewise/Models/ListPortalsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[ListPortalsError](src/AmazonIotSitewise/Errors/ListPortalsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdatePortalResponse&gt; UpdatePortal(UpdatePortalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The IoT SiteWise Monitor feature will no longer be open to new customers starting November 7, 2025. If you would like to use the IoT SiteWise Monitor feature, sign up prior to that date. Existing customers can continue to use the service as normal. For more information, see IoT SiteWise Monitor availability change. Updates an IoT SiteWise Monitor portal.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Portals.UpdatePortal(new UpdatePortalRequest { PortalId = "some example string" });
    // TODO: Handle 'response' of type UpdatePortalResponse
}
catch (ApiException<UpdatePortalError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdatePortalRequest](src/AmazonIotSitewise/Requests/Portals/UpdatePortalRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdatePortalResponse](src/AmazonIotSitewise/Models/UpdatePortalResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[UpdatePortalError](src/AmazonIotSitewise/Errors/UpdatePortalError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Projects

> Source: [Projects](src/AmazonIotSitewise/Api/Projects.cs)

<details>
<summary><code>Task&lt;BatchAssociateProjectAssetsResponse&gt; BatchAssociateProjectAssets2(BatchAssociateProjectAssets2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The IoT SiteWise Monitor feature will no longer be open to new customers starting November 7, 2025. If you would like to use the IoT SiteWise Monitor feature, sign up prior to that date. Existing customers can continue to use the service as normal. For more information, see IoT SiteWise Monitor availability change. Associates a group (batch) of assets with an IoT SiteWise Monitor project.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Projects.BatchAssociateProjectAssets2(new BatchAssociateProjectAssets2Request
    {
        ProjectId = "some example string",
    });
    // TODO: Handle 'response' of type BatchAssociateProjectAssetsResponse
}
catch (ApiException<BatchAssociateProjectAssets2Error> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchAssociateProjectAssets2Request](src/AmazonIotSitewise/Requests/Projects/BatchAssociateProjectAssets2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchAssociateProjectAssetsResponse](src/AmazonIotSitewise/Models/BatchAssociateProjectAssetsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[BatchAssociateProjectAssets2Error](src/AmazonIotSitewise/Errors/BatchAssociateProjectAssets2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;BatchDisassociateProjectAssetsResponse&gt; BatchDisassociateProjectAssets2(BatchDisassociateProjectAssets2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disassociates a group (batch) of assets from an IoT SiteWise Monitor project.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Projects.BatchDisassociateProjectAssets2(new BatchDisassociateProjectAssets2Request
    {
        ProjectId = "some example string",
    });
    // TODO: Handle 'response' of type BatchDisassociateProjectAssetsResponse
}
catch (ApiException<BatchDisassociateProjectAssets2Error> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchDisassociateProjectAssets2Request](src/AmazonIotSitewise/Requests/Projects/BatchDisassociateProjectAssets2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchDisassociateProjectAssetsResponse](src/AmazonIotSitewise/Models/BatchDisassociateProjectAssetsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[BatchDisassociateProjectAssets2Error](src/AmazonIotSitewise/Errors/BatchDisassociateProjectAssets2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateProjectResponse&gt; CreateProject(CreateProjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The IoT SiteWise Monitor feature will no longer be open to new customers starting November 7, 2025. If you would like to use the IoT SiteWise Monitor feature, sign up prior to that date. Existing customers can continue to use the service as normal. For more information, see IoT SiteWise Monitor availability change. Creates a project in the specified portal. Make sure that the project name and description don't contain confidential information.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Projects.CreateProject(new CreateProjectRequest());
    // TODO: Handle 'response' of type CreateProjectResponse
}
catch (ApiException<CreateProjectError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateProjectRequest](src/AmazonIotSitewise/Requests/Projects/CreateProjectRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateProjectResponse](src/AmazonIotSitewise/Models/CreateProjectResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[CreateProjectError](src/AmazonIotSitewise/Errors/CreateProjectError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteProject(DeleteProjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a project from IoT SiteWise Monitor.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Projects.DeleteProject(new DeleteProjectRequest { ProjectId = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteProjectError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteProjectRequest](src/AmazonIotSitewise/Requests/Projects/DeleteProjectRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[DeleteProjectError](src/AmazonIotSitewise/Errors/DeleteProjectError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeProjectResponse&gt; DescribeProject(DescribeProjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about a project.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Projects.DescribeProject(new DescribeProjectRequest
    {
        ProjectId = "some example string",
    });
    // TODO: Handle 'response' of type DescribeProjectResponse
}
catch (ApiException<DescribeProjectError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeProjectRequest](src/AmazonIotSitewise/Requests/Projects/DescribeProjectRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeProjectResponse](src/AmazonIotSitewise/Models/DescribeProjectResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[DescribeProjectError](src/AmazonIotSitewise/Errors/DescribeProjectError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListProjectAssetsResponse&gt; ListProjectAssets2(ListProjectAssets2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a paginated list of assets associated with an IoT SiteWise Monitor project.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Projects.ListProjectAssets2(new ListProjectAssets2Request
    {
        ProjectId = "some example string",
    });
    // TODO: Handle 'response' of type ListProjectAssetsResponse
}
catch (ApiException<ListProjectAssets2Error> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListProjectAssets2Request](src/AmazonIotSitewise/Requests/Projects/ListProjectAssets2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListProjectAssetsResponse](src/AmazonIotSitewise/Models/ListProjectAssetsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[ListProjectAssets2Error](src/AmazonIotSitewise/Errors/ListProjectAssets2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListProjectsResponse&gt; ListProjects(ListProjectsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a paginated list of projects for an IoT SiteWise Monitor portal.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Projects.ListProjects(new ListProjectsRequest { PortalId = "some example string" });
    // TODO: Handle 'response' of type ListProjectsResponse
}
catch (ApiException<ListProjectsError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListProjectsRequest](src/AmazonIotSitewise/Requests/Projects/ListProjectsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListProjectsResponse](src/AmazonIotSitewise/Models/ListProjectsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[ListProjectsError](src/AmazonIotSitewise/Errors/ListProjectsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateProject(UpdateProjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The IoT SiteWise Monitor feature will no longer be open to new customers starting November 7, 2025. If you would like to use the IoT SiteWise Monitor feature, sign up prior to that date. Existing customers can continue to use the service as normal. For more information, see IoT SiteWise Monitor availability change. Updates an IoT SiteWise Monitor project.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Projects.UpdateProject(new UpdateProjectRequest { ProjectId = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateProjectError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateProjectRequest](src/AmazonIotSitewise/Requests/Projects/UpdateProjectRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[UpdateProjectError](src/AmazonIotSitewise/Errors/UpdateProjectError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Properties

> Source: [Properties](src/AmazonIotSitewise/Api/Properties.cs)

<details>
<summary><code>Task&lt;BatchGetAssetPropertyAggregatesResponse&gt; BatchGetAssetPropertyAggregates(BatchGetAssetPropertyAggregatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets aggregated values (for example, average, minimum, and maximum) for one or more asset properties. For more information, see Querying aggregates in the IoT SiteWise User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Properties.BatchGetAssetPropertyAggregates(
        new BatchGetAssetPropertyAggregatesRequest());
    // TODO: Handle 'response' of type BatchGetAssetPropertyAggregatesResponse
}
catch (ApiException<BatchGetAssetPropertyAggregatesError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchGetAssetPropertyAggregatesRequest](src/AmazonIotSitewise/Requests/Properties/BatchGetAssetPropertyAggregatesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchGetAssetPropertyAggregatesResponse](src/AmazonIotSitewise/Models/BatchGetAssetPropertyAggregatesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[BatchGetAssetPropertyAggregatesError](src/AmazonIotSitewise/Errors/BatchGetAssetPropertyAggregatesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;BatchGetAssetPropertyValueResponse&gt; BatchGetAssetPropertyValue(BatchGetAssetPropertyValueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the current value for one or more asset properties. For more information, see Querying current values in the IoT SiteWise User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Properties.BatchGetAssetPropertyValue(new BatchGetAssetPropertyValueRequest());
    // TODO: Handle 'response' of type BatchGetAssetPropertyValueResponse
}
catch (ApiException<BatchGetAssetPropertyValueError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchGetAssetPropertyValueRequest](src/AmazonIotSitewise/Requests/Properties/BatchGetAssetPropertyValueRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchGetAssetPropertyValueResponse](src/AmazonIotSitewise/Models/BatchGetAssetPropertyValueResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[BatchGetAssetPropertyValueError](src/AmazonIotSitewise/Errors/BatchGetAssetPropertyValueError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;BatchGetAssetPropertyValueHistoryResponse&gt; BatchGetAssetPropertyValueHistory(BatchGetAssetPropertyValueHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the historical values for one or more asset properties. For more information, see Querying historical values in the IoT SiteWise User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Properties.BatchGetAssetPropertyValueHistory(
        new BatchGetAssetPropertyValueHistoryRequest());
    // TODO: Handle 'response' of type BatchGetAssetPropertyValueHistoryResponse
}
catch (ApiException<BatchGetAssetPropertyValueHistoryError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchGetAssetPropertyValueHistoryRequest](src/AmazonIotSitewise/Requests/Properties/BatchGetAssetPropertyValueHistoryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchGetAssetPropertyValueHistoryResponse](src/AmazonIotSitewise/Models/BatchGetAssetPropertyValueHistoryResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[BatchGetAssetPropertyValueHistoryError](src/AmazonIotSitewise/Errors/BatchGetAssetPropertyValueHistoryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;BatchPutAssetPropertyValueResponse&gt; BatchPutAssetPropertyValue(BatchPutAssetPropertyValueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sends a list of asset property values to IoT SiteWise. Each value is a timestamp-quality-value (TQV) data point. For more information, see Ingesting data using the API in the IoT SiteWise User Guide. To identify an asset property, you must specify one of the following: The assetId and propertyId of an asset property. A propertyAlias, which is a data stream alias (for example, /company/windfarm/3/turbine/7/temperature). To define an asset property's alias, see UpdateAssetProperty. With respect to Unix epoch time, IoT SiteWise accepts only TQVs that have a timestamp of no more than 7 days in the past and no more than 10 minutes in the future. IoT SiteWise rejects timestamps outside of the inclusive range of [-7 days, +10 minutes] and returns a TimestampOutOfRangeException error. For each asset property, IoT SiteWise overwrites TQVs with duplicate timestamps unless the newer TQV has a different quality. For example, if you store a TQV {T1, GOOD, V1}, then storing {T1, GOOD, V2} replaces the existing TQV. IoT SiteWise authorizes access to each BatchPutAssetPropertyValue entry individually. For more information, see BatchPutAssetPropertyValue authorization in the IoT SiteWise User Guide

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Properties.BatchPutAssetPropertyValue(new BatchPutAssetPropertyValueRequest());
    // TODO: Handle 'response' of type BatchPutAssetPropertyValueResponse
}
catch (ApiException<BatchPutAssetPropertyValueError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchPutAssetPropertyValueRequest](src/AmazonIotSitewise/Requests/Properties/BatchPutAssetPropertyValueRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchPutAssetPropertyValueResponse](src/AmazonIotSitewise/Models/BatchPutAssetPropertyValueResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[BatchPutAssetPropertyValueError](src/AmazonIotSitewise/Errors/BatchPutAssetPropertyValueError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeAssetPropertyResponse&gt; DescribeAssetProperty2(DescribeAssetProperty2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about an asset property. When you call this operation for an attribute property, this response includes the default attribute value that you define in the asset model. If you update the default value in the model, this operation's response includes the new default value. This operation doesn't return the value of the asset property. To get the value of an asset property, use GetAssetPropertyValue.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Properties.DescribeAssetProperty2(new DescribeAssetProperty2Request
    {
        AssetId = "some example string",
        PropertyId = "some example string",
    });
    // TODO: Handle 'response' of type DescribeAssetPropertyResponse
}
catch (ApiException<DescribeAssetProperty2Error> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeAssetProperty2Request](src/AmazonIotSitewise/Requests/Properties/DescribeAssetProperty2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeAssetPropertyResponse](src/AmazonIotSitewise/Models/DescribeAssetPropertyResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[DescribeAssetProperty2Error](src/AmazonIotSitewise/Errors/DescribeAssetProperty2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetAssetPropertyAggregatesResponse&gt; GetAssetPropertyAggregates(GetAssetPropertyAggregatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets aggregated values for an asset property. For more information, see Querying aggregates in the IoT SiteWise User Guide. To identify an asset property, you must specify one of the following: The assetId and propertyId of an asset property. A propertyAlias, which is a data stream alias (for example, /company/windfarm/3/turbine/7/temperature). To define an asset property's alias, see UpdateAssetProperty.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Properties.GetAssetPropertyAggregates(new GetAssetPropertyAggregatesRequest
    {
        AggregateTypes = [AggregateType.Average],
        Resolution = "some example string",
        StartDate = DateTimeOffset.Parse("2024-01-15T09:30:00Z"),
        EndDate = DateTimeOffset.Parse("2024-01-15T09:30:00Z"),
    });
    // TODO: Handle 'response' of type GetAssetPropertyAggregatesResponse
}
catch (ApiException<GetAssetPropertyAggregatesError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAssetPropertyAggregatesRequest](src/AmazonIotSitewise/Requests/Properties/GetAssetPropertyAggregatesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetAssetPropertyAggregatesResponse](src/AmazonIotSitewise/Models/GetAssetPropertyAggregatesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[GetAssetPropertyAggregatesError](src/AmazonIotSitewise/Errors/GetAssetPropertyAggregatesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetAssetPropertyValueResponse&gt; GetAssetPropertyValue(GetAssetPropertyValueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets an asset property's current value. For more information, see Querying current values in the IoT SiteWise User Guide. To identify an asset property, you must specify one of the following: The assetId and propertyId of an asset property. A propertyAlias, which is a data stream alias (for example, /company/windfarm/3/turbine/7/temperature). To define an asset property's alias, see UpdateAssetProperty.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Properties.GetAssetPropertyValue(new GetAssetPropertyValueRequest());
    // TODO: Handle 'response' of type GetAssetPropertyValueResponse
}
catch (ApiException<GetAssetPropertyValueError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAssetPropertyValueRequest](src/AmazonIotSitewise/Requests/Properties/GetAssetPropertyValueRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetAssetPropertyValueResponse](src/AmazonIotSitewise/Models/GetAssetPropertyValueResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[GetAssetPropertyValueError](src/AmazonIotSitewise/Errors/GetAssetPropertyValueError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetAssetPropertyValueHistoryResponse&gt; GetAssetPropertyValueHistory(GetAssetPropertyValueHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the history of an asset property's values. For more information, see Querying historical values in the IoT SiteWise User Guide. To identify an asset property, you must specify one of the following: The assetId and propertyId of an asset property. A propertyAlias, which is a data stream alias (for example, /company/windfarm/3/turbine/7/temperature). To define an asset property's alias, see UpdateAssetProperty.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Properties.GetAssetPropertyValueHistory(new GetAssetPropertyValueHistoryRequest());
    // TODO: Handle 'response' of type GetAssetPropertyValueHistoryResponse
}
catch (ApiException<GetAssetPropertyValueHistoryError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAssetPropertyValueHistoryRequest](src/AmazonIotSitewise/Requests/Properties/GetAssetPropertyValueHistoryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetAssetPropertyValueHistoryResponse](src/AmazonIotSitewise/Models/GetAssetPropertyValueHistoryResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[GetAssetPropertyValueHistoryError](src/AmazonIotSitewise/Errors/GetAssetPropertyValueHistoryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetInterpolatedAssetPropertyValuesResponse&gt; GetInterpolatedAssetPropertyValues(GetInterpolatedAssetPropertyValuesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get interpolated values for an asset property for a specified time interval, during a period of time. If your time series is missing data points during the specified time interval, you can use interpolation to estimate the missing data. For example, you can use this operation to return the interpolated temperature values for a wind turbine every 24 hours over a duration of 7 days. To identify an asset property, you must specify one of the following: The assetId and propertyId of an asset property. A propertyAlias, which is a data stream alias (for example, /company/windfarm/3/turbine/7/temperature). To define an asset property's alias, see UpdateAssetProperty.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Properties.GetInterpolatedAssetPropertyValues(
        new GetInterpolatedAssetPropertyValuesRequest
        {
            StartTimeInSeconds = 1,
            EndTimeInSeconds = 1,
            Quality = QualityVariantCccbdl.Good,
            IntervalInSeconds = 1,
            Type = "some example string",
        });
    // TODO: Handle 'response' of type GetInterpolatedAssetPropertyValuesResponse
}
catch (ApiException<GetInterpolatedAssetPropertyValuesError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetInterpolatedAssetPropertyValuesRequest](src/AmazonIotSitewise/Requests/Properties/GetInterpolatedAssetPropertyValuesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetInterpolatedAssetPropertyValuesResponse](src/AmazonIotSitewise/Models/GetInterpolatedAssetPropertyValuesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[GetInterpolatedAssetPropertyValuesError](src/AmazonIotSitewise/Errors/GetInterpolatedAssetPropertyValuesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListAssetModelPropertiesResponse&gt; ListAssetModelProperties2(ListAssetModelProperties2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a paginated list of properties associated with an asset model. If you update properties associated with the model before you finish listing all the properties, you need to start all over again.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Properties.ListAssetModelProperties2(new ListAssetModelProperties2Request
    {
        AssetModelId = "some example string",
    });
    // TODO: Handle 'response' of type ListAssetModelPropertiesResponse
}
catch (ApiException<ListAssetModelProperties2Error> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAssetModelProperties2Request](src/AmazonIotSitewise/Requests/Properties/ListAssetModelProperties2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAssetModelPropertiesResponse](src/AmazonIotSitewise/Models/ListAssetModelPropertiesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[ListAssetModelProperties2Error](src/AmazonIotSitewise/Errors/ListAssetModelProperties2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListAssetPropertiesResponse&gt; ListAssetProperties2(ListAssetProperties2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a paginated list of properties associated with an asset. If you update properties associated with the model before you finish listing all the properties, you need to start all over again.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Properties.ListAssetProperties2(new ListAssetProperties2Request
    {
        AssetId = "some example string",
    });
    // TODO: Handle 'response' of type ListAssetPropertiesResponse
}
catch (ApiException<ListAssetProperties2Error> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAssetProperties2Request](src/AmazonIotSitewise/Requests/Properties/ListAssetProperties2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAssetPropertiesResponse](src/AmazonIotSitewise/Models/ListAssetPropertiesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[ListAssetProperties2Error](src/AmazonIotSitewise/Errors/ListAssetProperties2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; UpdateAssetProperty2(UpdateAssetProperty2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an asset property's alias and notification state. This operation overwrites the property's existing alias and notification state. To keep your existing property's alias or notification state, you must include the existing values in the UpdateAssetProperty request. For more information, see DescribeAssetProperty.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Properties.UpdateAssetProperty2(new UpdateAssetProperty2Request
    {
        AssetId = "some example string",
        PropertyId = "some example string",
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<UpdateAssetProperty2Error> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateAssetProperty2Request](src/AmazonIotSitewise/Requests/Properties/UpdateAssetProperty2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[UpdateAssetProperty2Error](src/AmazonIotSitewise/Errors/UpdateAssetProperty2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Queries

> Source: [Queries](src/AmazonIotSitewise/Api/Queries.cs)

<details>
<summary><code>Task&lt;DescribeQueryResponse&gt; DescribeQuery(DescribeQueryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about a query, including its status.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Queries.DescribeQuery(new DescribeQueryRequest
    {
        WorkspaceName = "some example string",
        QueryId = "some example string",
    });
    // TODO: Handle 'response' of type DescribeQueryResponse
}
catch (ApiException<DescribeQueryError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeQueryRequest](src/AmazonIotSitewise/Requests/Queries/DescribeQueryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeQueryResponse](src/AmazonIotSitewise/Models/DescribeQueryResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[DescribeQueryError](src/AmazonIotSitewise/Errors/DescribeQueryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ExecuteQueryResponse&gt; ExecuteQuery(ExecuteQueryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Run SQL queries to retrieve metadata and time-series data from asset models, assets, measurements, metrics, transforms, and aggregates.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Queries.ExecuteQuery(new ExecuteQueryRequest());
    // TODO: Handle 'response' of type ExecuteQueryResponse
}
catch (ApiException<ExecuteQueryError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ExecuteQueryRequest](src/AmazonIotSitewise/Requests/Queries/ExecuteQueryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ExecuteQueryResponse](src/AmazonIotSitewise/Models/ExecuteQueryResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[ExecuteQueryError](src/AmazonIotSitewise/Errors/ExecuteQueryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListQueriesResponse&gt; ListQueries(ListQueriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a paginated list of queries for a workspace.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Queries.ListQueries(new ListQueriesRequest { WorkspaceName = "some example string" });
    // TODO: Handle 'response' of type ListQueriesResponse
}
catch (ApiException<ListQueriesError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListQueriesRequest](src/AmazonIotSitewise/Requests/Queries/ListQueriesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListQueriesResponse](src/AmazonIotSitewise/Models/ListQueriesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[ListQueriesError](src/AmazonIotSitewise/Errors/ListQueriesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartQueryResponse&gt; StartQuery(StartQueryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts an asynchronous SQL query against workspace telemetry, annotations, data segment, and dataset data.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Queries.StartQuery(new StartQueryRequest { WorkspaceName = "some example string" });
    // TODO: Handle 'response' of type StartQueryResponse
}
catch (ApiException<StartQueryError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartQueryRequest](src/AmazonIotSitewise/Requests/Queries/StartQueryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartQueryResponse](src/AmazonIotSitewise/Models/StartQueryResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[StartQueryError](src/AmazonIotSitewise/Errors/StartQueryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Searches

> Source: [Searches](src/AmazonIotSitewise/Api/Searches.cs)

<details>
<summary><code>Task&lt;DescribeSearchResponse&gt; DescribeSearch(DescribeSearchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the current status and metadata of a single search, including the query that was submitted, the search type, and — when the search has failed — the reason. Use this to poll a search started with StartSearch until it reaches a terminal status (SUCCEEDED or FAILED).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Searches.DescribeSearch(new DescribeSearchRequest
    {
        WorkspaceName = "some example string",
        SearchId = "some example string",
    });
    // TODO: Handle 'response' of type DescribeSearchResponse
}
catch (ApiException<DescribeSearchError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeSearchRequest](src/AmazonIotSitewise/Requests/Searches/DescribeSearchRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeSearchResponse](src/AmazonIotSitewise/Models/DescribeSearchResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[DescribeSearchError](src/AmazonIotSitewise/Errors/DescribeSearchError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListSearchesResponse&gt; ListSearches(ListSearchesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the searches in a workspace, most recently started first. Results can be narrowed with optional filters (status, search type, group, and started-at time range) and are paginated: when nextToken is present, pass it on a subsequent call to retrieve the next page.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Searches.ListSearches(new ListSearchesRequest
    {
        WorkspaceName = "some example string",
    });
    // TODO: Handle 'response' of type ListSearchesResponse
}
catch (ApiException<ListSearchesError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListSearchesRequest](src/AmazonIotSitewise/Requests/Searches/ListSearchesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListSearchesResponse](src/AmazonIotSitewise/Models/ListSearchesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[ListSearchesError](src/AmazonIotSitewise/Errors/ListSearchesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartSearchResponse&gt; StartSearch(StartSearchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts an asynchronous search over the data in a workspace. The search runs in the background; the response returns immediately with a searchId and an initial status of QUEUED. Use DescribeSearch to poll for completion and GetSearchResults to retrieve the results once the search reaches SUCCEEDED. The request is idempotent on clientToken: repeating a call with the same token returns the original search instead of starting a new one.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Searches.StartSearch(new StartSearchRequest { WorkspaceName = "some example string" });
    // TODO: Handle 'response' of type StartSearchResponse
}
catch (ApiException<StartSearchError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartSearchRequest](src/AmazonIotSitewise/Requests/Searches/StartSearchRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartSearchResponse](src/AmazonIotSitewise/Models/StartSearchResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[StartSearchError](src/AmazonIotSitewise/Errors/StartSearchError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Tags

> Source: [Tags](src/AmazonIotSitewise/Api/Tags.cs)

<details>
<summary><code>Task&lt;ListTagsForResourceResponse&gt; ListTagsForResource(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the list of tags for an IoT SiteWise resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.ListTagsForResource(new ListTagsForResourceRequest
    {
        ResourceArn = "some example string",
    });
    // TODO: Handle 'response' of type ListTagsForResourceResponse
}
catch (ApiException<ListTagsForResourceError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsForResourceRequest](src/AmazonIotSitewise/Requests/Tags/ListTagsForResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListTagsForResourceResponse](src/AmazonIotSitewise/Models/ListTagsForResourceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResourceError](src/AmazonIotSitewise/Errors/ListTagsForResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; TagResource(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds tags to an IoT SiteWise resource. If a tag already exists for the resource, this operation updates the tag's value.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.TagResource(new TagResourceRequest { ResourceArn = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<TagResourceError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagResourceRequest](src/AmazonIotSitewise/Requests/Tags/TagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[TagResourceError](src/AmazonIotSitewise/Errors/TagResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UntagResource(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes a tag from an IoT SiteWise resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.UntagResource(new UntagResourceRequest
    {
        ResourceArn = "some example string",
        TagKeys = ["some example string"],
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UntagResourceError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagResourceRequest](src/AmazonIotSitewise/Requests/Tags/UntagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[UntagResourceError](src/AmazonIotSitewise/Errors/UntagResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Tasks

> Source: [Tasks](src/AmazonIotSitewise/Api/Tasks.cs)

<details>
<summary><code>Task&lt;CreateTaskResponse&gt; CreateTask(CreateTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new task in the specified workspace. A task defines a reusable containerized compute workload that can be referenced by one or more pipeline compute nodes. Specify a containerTaskConfiguration for custom container workloads with configurable ECR image, processing type, processing unit, and environment variables.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tasks.CreateTask(new CreateTaskRequest { WorkspaceName = "some example string" });
    // TODO: Handle 'response' of type CreateTaskResponse
}
catch (ApiException<CreateTaskError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateTaskRequest](src/AmazonIotSitewise/Requests/Tasks/CreateTaskRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateTaskResponse](src/AmazonIotSitewise/Models/CreateTaskResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[CreateTaskError](src/AmazonIotSitewise/Errors/CreateTaskError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteTaskResponse&gt; DeleteTask(DeleteTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a task from the specified workspace. A task cannot be deleted if it is currently referenced by any existing pipeline. Remove the task from all pipelines before attempting to delete it.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tasks.DeleteTask(new DeleteTaskRequest
    {
        WorkspaceName = "some example string",
        TaskName = "some example string",
    });
    // TODO: Handle 'response' of type DeleteTaskResponse
}
catch (ApiException<DeleteTaskError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteTaskRequest](src/AmazonIotSitewise/Requests/Tasks/DeleteTaskRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteTaskResponse](src/AmazonIotSitewise/Models/DeleteTaskResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[DeleteTaskError](src/AmazonIotSitewise/Errors/DeleteTaskError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeTaskResponse&gt; DescribeTask(DescribeTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves detailed information about a specific task in a workspace.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tasks.DescribeTask(new DescribeTaskRequest
    {
        WorkspaceName = "some example string",
        TaskName = "some example string",
    });
    // TODO: Handle 'response' of type DescribeTaskResponse
}
catch (ApiException<DescribeTaskError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeTaskRequest](src/AmazonIotSitewise/Requests/Tasks/DescribeTaskRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeTaskResponse](src/AmazonIotSitewise/Models/DescribeTaskResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[DescribeTaskError](src/AmazonIotSitewise/Errors/DescribeTaskError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListTasksResponse&gt; ListTasks(ListTasksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists tasks in a workspace. To get complete details about a task, use DescribeTask.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tasks.ListTasks(new ListTasksRequest { WorkspaceName = "some example string" });
    // TODO: Handle 'response' of type ListTasksResponse
}
catch (ApiException<ListTasksError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTasksRequest](src/AmazonIotSitewise/Requests/Tasks/ListTasksRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListTasksResponse](src/AmazonIotSitewise/Models/ListTasksResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[ListTasksError](src/AmazonIotSitewise/Errors/ListTasksError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateTaskResponse&gt; UpdateTask(UpdateTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an existing task in the specified workspace. Only the fields provided in the request are updated; fields not included in the request are preserved unchanged.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tasks.UpdateTask(new UpdateTaskRequest
    {
        WorkspaceName = "some example string",
        TaskName = "some example string",
    });
    // TODO: Handle 'response' of type UpdateTaskResponse
}
catch (ApiException<UpdateTaskError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateTaskRequest](src/AmazonIotSitewise/Requests/Tasks/UpdateTaskRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateTaskResponse](src/AmazonIotSitewise/Models/UpdateTaskResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[UpdateTaskError](src/AmazonIotSitewise/Errors/UpdateTaskError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## TimeSeries

> Source: [TimeSeries](src/AmazonIotSitewise/Api/TimeSeries.cs)

<details>
<summary><code>Task&lt;string&gt; AssociateTimeSeriesToAssetProperty(AssociateTimeSeriesToAssetPropertyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Associates a time series (data stream) with an asset property.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.TimeSeries.AssociateTimeSeriesToAssetProperty(
        new AssociateTimeSeriesToAssetPropertyRequest
        {
            Alias = "some example string",
            AssetId = "some example string",
            PropertyId = "some example string",
        });
    // TODO: Handle 'response' of type string
}
catch (ApiException<AssociateTimeSeriesToAssetPropertyError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AssociateTimeSeriesToAssetPropertyRequest](src/AmazonIotSitewise/Requests/TimeSeries/AssociateTimeSeriesToAssetPropertyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[AssociateTimeSeriesToAssetPropertyError](src/AmazonIotSitewise/Errors/AssociateTimeSeriesToAssetPropertyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; DeleteTimeSeries(DeleteTimeSeriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a time series (data stream). If you delete a time series that's associated with an asset property, the asset property still exists, but the time series will no longer be associated with this asset property. You can't delete a time series until all of its data segments have been deleted from session datasets. To identify a time series, do one of the following: If the time series isn't associated with an asset property, specify the alias of the time series. If the time series is associated with an asset property, specify one of the following: The alias of the time series. The assetId and propertyId that identifies the asset property.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.TimeSeries.DeleteTimeSeries(new DeleteTimeSeriesRequest());
    // TODO: Handle 'response' of type string
}
catch (ApiException<DeleteTimeSeriesError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteTimeSeriesRequest](src/AmazonIotSitewise/Requests/TimeSeries/DeleteTimeSeriesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[DeleteTimeSeriesError](src/AmazonIotSitewise/Errors/DeleteTimeSeriesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeTimeSeriesResponse&gt; DescribeTimeSeries(DescribeTimeSeriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about a time series (data stream). To identify a time series, do one of the following: If the time series isn't associated with an asset property, specify the alias of the time series. If the time series is associated with an asset property, specify one of the following: The alias of the time series. The assetId and propertyId that identifies the asset property.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.TimeSeries.DescribeTimeSeries(new DescribeTimeSeriesRequest());
    // TODO: Handle 'response' of type DescribeTimeSeriesResponse
}
catch (ApiException<DescribeTimeSeriesError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeTimeSeriesRequest](src/AmazonIotSitewise/Requests/TimeSeries/DescribeTimeSeriesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeTimeSeriesResponse](src/AmazonIotSitewise/Models/DescribeTimeSeriesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[DescribeTimeSeriesError](src/AmazonIotSitewise/Errors/DescribeTimeSeriesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; DisassociateTimeSeriesFromAssetProperty(DisassociateTimeSeriesFromAssetPropertyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disassociates a time series (data stream) from an asset property.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.TimeSeries.DisassociateTimeSeriesFromAssetProperty(
        new DisassociateTimeSeriesFromAssetPropertyRequest
        {
            Alias = "some example string",
            AssetId = "some example string",
            PropertyId = "some example string",
        });
    // TODO: Handle 'response' of type string
}
catch (ApiException<DisassociateTimeSeriesFromAssetPropertyError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisassociateTimeSeriesFromAssetPropertyRequest](src/AmazonIotSitewise/Requests/TimeSeries/DisassociateTimeSeriesFromAssetPropertyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[DisassociateTimeSeriesFromAssetPropertyError](src/AmazonIotSitewise/Errors/DisassociateTimeSeriesFromAssetPropertyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListTimeSeriesResponse&gt; ListTimeSeries(ListTimeSeriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a paginated list of time series (data streams).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.TimeSeries.ListTimeSeries(new ListTimeSeriesRequest());
    // TODO: Handle 'response' of type ListTimeSeriesResponse
}
catch (ApiException<ListTimeSeriesError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTimeSeriesRequest](src/AmazonIotSitewise/Requests/TimeSeries/ListTimeSeriesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListTimeSeriesResponse](src/AmazonIotSitewise/Models/ListTimeSeriesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[ListTimeSeriesError](src/AmazonIotSitewise/Errors/ListTimeSeriesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Workspaces

> Source: [Workspaces](src/AmazonIotSitewise/Api/Workspaces.cs)

<details>
<summary><code>Task&lt;CreateWorkspaceResponse&gt; CreateWorkspace(CreateWorkspaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a workspace in IoT SiteWise. A workspace isolates its resources, such as datasets, time series, pipelines, and tasks, and their data from other workspaces, and has its own quotas and throttling limits. You must specify an encryption configuration when you create a workspace. The operation returns immediately with the workspace in the CREATING state. Provisioning completes asynchronously, after which the workspace state is ACTIVE, or FAILED if provisioning doesn't complete.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Workspaces.CreateWorkspace(new CreateWorkspaceRequest());
    // TODO: Handle 'response' of type CreateWorkspaceResponse
}
catch (ApiException<CreateWorkspaceError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateWorkspaceRequest](src/AmazonIotSitewise/Requests/Workspaces/CreateWorkspaceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateWorkspaceResponse](src/AmazonIotSitewise/Models/CreateWorkspaceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[CreateWorkspaceError](src/AmazonIotSitewise/Errors/CreateWorkspaceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteWorkspaceResponse&gt; DeleteWorkspace(DeleteWorkspaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a workspace. Before you delete a workspace, you must delete all resources contained in or associated with the workspace, such as datasets, time series, pipelines, and tasks.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Workspaces.DeleteWorkspace(new DeleteWorkspaceRequest
    {
        WorkspaceName = "some example string",
    });
    // TODO: Handle 'response' of type DeleteWorkspaceResponse
}
catch (ApiException<DeleteWorkspaceError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteWorkspaceRequest](src/AmazonIotSitewise/Requests/Workspaces/DeleteWorkspaceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteWorkspaceResponse](src/AmazonIotSitewise/Models/DeleteWorkspaceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[DeleteWorkspaceError](src/AmazonIotSitewise/Errors/DeleteWorkspaceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeWorkspaceResponse&gt; DescribeWorkspace(DescribeWorkspaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about a workspace.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Workspaces.DescribeWorkspace(new DescribeWorkspaceRequest
    {
        WorkspaceName = "some example string",
    });
    // TODO: Handle 'response' of type DescribeWorkspaceResponse
}
catch (ApiException<DescribeWorkspaceError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeWorkspaceRequest](src/AmazonIotSitewise/Requests/Workspaces/DescribeWorkspaceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeWorkspaceResponse](src/AmazonIotSitewise/Models/DescribeWorkspaceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[DescribeWorkspaceError](src/AmazonIotSitewise/Errors/DescribeWorkspaceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListWorkspacesResponse&gt; ListWorkspaces(ListWorkspacesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a paginated list of workspaces. Use the nextToken parameter to retrieve additional results.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Workspaces.ListWorkspaces(new ListWorkspacesRequest());
    // TODO: Handle 'response' of type ListWorkspacesResponse
}
catch (ApiException<ListWorkspacesError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListWorkspacesRequest](src/AmazonIotSitewise/Requests/Workspaces/ListWorkspacesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListWorkspacesResponse](src/AmazonIotSitewise/Models/ListWorkspacesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[ListWorkspacesError](src/AmazonIotSitewise/Errors/ListWorkspacesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateWorkspaceResponse&gt; UpdateWorkspace(UpdateWorkspaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a workspace. You can update only workspaces in the ACTIVE or FAILED state. Fields that you omit from the request are left unchanged. To recover a workspace in the FAILED state, call this operation and supply its encryption configuration again.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Workspaces.UpdateWorkspace(new UpdateWorkspaceRequest
    {
        WorkspaceName = "some example string",
    });
    // TODO: Handle 'response' of type UpdateWorkspaceResponse
}
catch (ApiException<UpdateWorkspaceError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateWorkspaceRequest](src/AmazonIotSitewise/Requests/Workspaces/UpdateWorkspaceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateWorkspaceResponse](src/AmazonIotSitewise/Models/UpdateWorkspaceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotSitewise/Core/Exceptions/ApiException.cs)&lt;[UpdateWorkspaceError](src/AmazonIotSitewise/Errors/UpdateWorkspaceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

