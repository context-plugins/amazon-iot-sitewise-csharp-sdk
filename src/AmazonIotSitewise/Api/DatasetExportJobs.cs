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
using AmazonIotSitewise.Requests.DatasetExportJobs;

namespace AmazonIotSitewise.Api;

public sealed class DatasetExportJobs
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal DatasetExportJobs(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Dataset Export Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateDatasetExportJobResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateDatasetExportJobError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Starts an asynchronous job that exports dataset and time-series data from a workspace to Amazon S3. The operation returns a jobId immediately; poll DescribeDatasetExportJob to track progress and ListDatasetExportJobs to enumerate a workspace's jobs.
    /// </remarks>
    public Task<CreateDatasetExportJobResponse> CreateDatasetExportJob(CreateDatasetExportJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/workspaces/{workspaceName}/dataset-export-jobs"),
            [new TemplateParam("workspaceName", request.WorkspaceName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateDatasetExportJobResponse>(),
            CreateDatasetExportJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Dataset Export Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateDatasetExportJobResponse"/> of <see cref="CreateDatasetExportJobError"/> instance.</returns>
    /// <remarks>
    /// Starts an asynchronous job that exports dataset and time-series data from a workspace to Amazon S3. The operation returns a jobId immediately; poll DescribeDatasetExportJob to track progress and ListDatasetExportJobs to enumerate a workspace's jobs.
    /// </remarks>
    public Task<ApiResult<CreateDatasetExportJobResponse, CreateDatasetExportJobError>> CreateDatasetExportJobAsResult(CreateDatasetExportJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/workspaces/{workspaceName}/dataset-export-jobs"),
            [new TemplateParam("workspaceName", request.WorkspaceName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateDatasetExportJobResponse>(),
            CreateDatasetExportJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Dataset Export Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeDatasetExportJobResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeDatasetExportJobError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves information about a dataset export job.
    /// </remarks>
    public Task<DescribeDatasetExportJobResponse> DescribeDatasetExportJob(DescribeDatasetExportJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/workspaces/{workspaceName}/dataset-export-jobs/{jobId}"),
            [new TemplateParam("workspaceName", request.WorkspaceName), new TemplateParam("jobId", request.JobId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeDatasetExportJobResponse>(),
            DescribeDatasetExportJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Dataset Export Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeDatasetExportJobResponse"/> of <see cref="DescribeDatasetExportJobError"/> instance.</returns>
    /// <remarks>
    /// Retrieves information about a dataset export job.
    /// </remarks>
    public Task<ApiResult<DescribeDatasetExportJobResponse, DescribeDatasetExportJobError>> DescribeDatasetExportJobAsResult(DescribeDatasetExportJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/workspaces/{workspaceName}/dataset-export-jobs/{jobId}"),
            [new TemplateParam("workspaceName", request.WorkspaceName), new TemplateParam("jobId", request.JobId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeDatasetExportJobResponse>(),
            DescribeDatasetExportJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Dataset Export Jobs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListDatasetExportJobsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListDatasetExportJobsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a paginated list of dataset export jobs for a workspace.
    /// </remarks>
    public Task<ListDatasetExportJobsResponse> ListDatasetExportJobs(ListDatasetExportJobsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/workspaces/{workspaceName}/dataset-export-jobs"),
            [new TemplateParam("workspaceName", request.WorkspaceName)],
            [
                new Param("filter", request.Filter),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListDatasetExportJobsResponse>(),
            ListDatasetExportJobsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Dataset Export Jobs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListDatasetExportJobsResponse"/> of <see cref="ListDatasetExportJobsError"/> instance.</returns>
    /// <remarks>
    /// Retrieves a paginated list of dataset export jobs for a workspace.
    /// </remarks>
    public Task<ApiResult<ListDatasetExportJobsResponse, ListDatasetExportJobsError>> ListDatasetExportJobsAsResult(ListDatasetExportJobsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/workspaces/{workspaceName}/dataset-export-jobs"),
            [new TemplateParam("workspaceName", request.WorkspaceName)],
            [
                new Param("filter", request.Filter),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListDatasetExportJobsResponse>(),
            ListDatasetExportJobsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
