using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Models;
using AmazonIotSitewise.Models.Enums;

namespace AmazonIotSitewise.Models;

public record CancelPipelineExecutionResponse
{
    /// <summary>
    /// The current execution state of the pipeline. Can only be CANCELLING or CANCELLED.
    /// </summary>
    [JsonPropertyName("state")]
    public required StateAwsIoTSiteWiseCancelApi State
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
