namespace AmazonIotSitewise.Requests.Jobs;

/// <summary>
/// The inputs of the DescribeBulkImportJob operation.
/// </summary>
public sealed record DescribeBulkImportJobRequest
{
    /// <summary>
    /// The ID of the job.
    /// </summary>
    public required string JobId { get; init; }

    /// <summary>
    /// The name of the workspace.
    /// </summary>
    public string? WorkspaceName { get; init; }
}
