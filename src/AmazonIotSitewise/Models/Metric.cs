using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Extensions;
using AmazonIotSitewise.Core.Models;

namespace AmazonIotSitewise.Models;

public record Metric
{
    /// <summary>
    /// The mathematical expression that defines the metric aggregation function. You can specify up to 10 variables per expression. You can specify up to 10 functions per expression. For more information, see Quotas in the IoT SiteWise User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("expression")]
    public string? Expression { get; init; }

    /// <summary>
    /// The list of variables used in the expression.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("variables")]
    public IReadOnlyList<ExpressionVariable>? Variables { get; init; }

    [JsonPropertyName("window")]
    public required MetricWindow Window
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("processingConfig")]
    public MetricProcessingConfig? ProcessingConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Metric? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Expression.ValueEquals(other.Expression)
            && Variables.ValueEquals(other.Variables)
            && Window.ValueEquals(other.Window)
            && ProcessingConfig.ValueEquals(other.ProcessingConfig)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Expression);
        hash.AddValue(Variables);
        hash.AddValue(Window);
        hash.AddValue(ProcessingConfig);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
