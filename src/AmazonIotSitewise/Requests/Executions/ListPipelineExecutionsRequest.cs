using System;
using AmazonIotSitewise.Models.Enums;

namespace AmazonIotSitewise.Requests.Executions;

/// <summary>
/// The inputs of the ListPipelineExecutions operation.
/// </summary>
public sealed record ListPipelineExecutionsRequest
{
    /// <summary>
    /// The name of the workspace.
    /// </summary>
    public required string WorkspaceName { get; init; }

    /// <summary>
    /// The name of the pipeline.
    /// </summary>
    public required string PipelineName { get; init; }

    /// <summary>
    /// The token to be used for the next set of paginated results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return per request. This is an upper bound; the actual number of results may be less. Default: 50.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// Filter by execution state. If not specified, executions in all states are returned.
    /// </summary>
    public StateListPipelineExecutions? State { get; init; }

    /// <summary>
    /// Inclusive lower bound on execution start time (ISO-8601). Only executions with startTime &amp;gt;= startTimeAfter are returned. Cannot be combined with endTimeAfter or endTimeBefore.
    /// </summary>
    public DateTimeOffset? StartTimeAfter { get; init; }

    /// <summary>
    /// Exclusive upper bound on execution start time (ISO-8601). Only executions with startTime &amp;lt; startTimeBefore are returned. Cannot be combined with endTimeAfter or endTimeBefore.
    /// </summary>
    public DateTimeOffset? StartTimeBefore { get; init; }

    /// <summary>
    /// Inclusive lower bound on execution end time (ISO-8601). Only executions with endTime &amp;gt;= endTimeAfter are returned. Cannot be combined with startTimeAfter or startTimeBefore. Only matches executions in terminal states.
    /// </summary>
    public DateTimeOffset? EndTimeAfter { get; init; }

    /// <summary>
    /// Exclusive upper bound on execution end time (ISO-8601). Only executions with endTime &amp;lt; endTimeBefore are returned. Cannot be combined with startTimeAfter or startTimeBefore. Only matches executions in terminal states.
    /// </summary>
    public DateTimeOffset? EndTimeBefore { get; init; }
}
