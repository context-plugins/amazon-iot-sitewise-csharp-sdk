using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AmazonIotSitewise.Core;
using AmazonIotSitewise.Core.Exceptions;
using AmazonIotSitewise.Core.Models;
using AmazonIotSitewise.Core.Request;
using AmazonIotSitewise.Core.Response;
using AmazonIotSitewise.Errors;
using AmazonIotSitewise.Models;
using AmazonIotSitewise.Requests.ConfigurationApi;

namespace AmazonIotSitewise.Api;

public sealed class ConfigurationApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal ConfigurationApi(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Describe Default Encryption Configuration
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeDefaultEncryptionConfigurationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeDefaultEncryptionConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves information about the default encryption configuration for the Amazon Web Services account in the default or specified Region. For more information, see Key management in the IoT SiteWise User Guide.
    /// </remarks>
    public Task<DescribeDefaultEncryptionConfigurationResponse> DescribeDefaultEncryptionConfiguration(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/configuration/account/encryption"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeDefaultEncryptionConfigurationResponse>(),
            DescribeDefaultEncryptionConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Default Encryption Configuration
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeDefaultEncryptionConfigurationResponse"/> of <see cref="DescribeDefaultEncryptionConfigurationError"/> instance.</returns>
    /// <remarks>
    /// Retrieves information about the default encryption configuration for the Amazon Web Services account in the default or specified Region. For more information, see Key management in the IoT SiteWise User Guide.
    /// </remarks>
    public Task<ApiResult<DescribeDefaultEncryptionConfigurationResponse, DescribeDefaultEncryptionConfigurationError>> DescribeDefaultEncryptionConfigurationAsResult(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/configuration/account/encryption"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeDefaultEncryptionConfigurationResponse>(),
            DescribeDefaultEncryptionConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Storage Configuration
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeStorageConfigurationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeStorageConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves information about the storage configuration for IoT SiteWise.
    /// </remarks>
    public Task<DescribeStorageConfigurationResponse> DescribeStorageConfiguration(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/configuration/account/storage"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeStorageConfigurationResponse>(),
            DescribeStorageConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Storage Configuration
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeStorageConfigurationResponse"/> of <see cref="DescribeStorageConfigurationError"/> instance.</returns>
    /// <remarks>
    /// Retrieves information about the storage configuration for IoT SiteWise.
    /// </remarks>
    public Task<ApiResult<DescribeStorageConfigurationResponse, DescribeStorageConfigurationError>> DescribeStorageConfigurationAsResult(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/configuration/account/storage"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeStorageConfigurationResponse>(),
            DescribeStorageConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Put Default Encryption Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PutDefaultEncryptionConfigurationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PutDefaultEncryptionConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Sets the default encryption configuration for the Amazon Web Services account. For more information, see Key management in the IoT SiteWise User Guide.
    /// </remarks>
    public Task<PutDefaultEncryptionConfigurationResponse> PutDefaultEncryptionConfiguration(PutDefaultEncryptionConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/configuration/account/encryption"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<PutDefaultEncryptionConfigurationResponse>(),
            PutDefaultEncryptionConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Put Default Encryption Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="PutDefaultEncryptionConfigurationResponse"/> of <see cref="PutDefaultEncryptionConfigurationError"/> instance.</returns>
    /// <remarks>
    /// Sets the default encryption configuration for the Amazon Web Services account. For more information, see Key management in the IoT SiteWise User Guide.
    /// </remarks>
    public Task<ApiResult<PutDefaultEncryptionConfigurationResponse, PutDefaultEncryptionConfigurationError>> PutDefaultEncryptionConfigurationAsResult(PutDefaultEncryptionConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/configuration/account/encryption"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<PutDefaultEncryptionConfigurationResponse>(),
            PutDefaultEncryptionConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Put Storage Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PutStorageConfigurationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PutStorageConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Configures storage settings for IoT SiteWise.
    /// </remarks>
    public Task<PutStorageConfigurationResponse> PutStorageConfiguration(PutStorageConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/configuration/account/storage"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<PutStorageConfigurationResponse>(),
            PutStorageConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Put Storage Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="PutStorageConfigurationResponse"/> of <see cref="PutStorageConfigurationError"/> instance.</returns>
    /// <remarks>
    /// Configures storage settings for IoT SiteWise.
    /// </remarks>
    public Task<ApiResult<PutStorageConfigurationResponse, PutStorageConfigurationError>> PutStorageConfigurationAsResult(PutStorageConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/configuration/account/storage"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<PutStorageConfigurationResponse>(),
            PutStorageConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
