using AmazonIotSitewise.Models;

namespace AmazonIotSitewise.Requests.Jobs;

/// <summary>
/// The inputs of the CreateBulkImportJob operation.
/// </summary>
public sealed record CreateBulkImportJobRequest
{
    public JobsRequest? Body { get; init; }
}
