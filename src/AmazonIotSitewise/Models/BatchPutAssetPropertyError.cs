using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Extensions;
using AmazonIotSitewise.Core.Models;
using AmazonIotSitewise.Models.Enums;

namespace AmazonIotSitewise.Models;

public record BatchPutAssetPropertyError
{
    /// <summary>
    /// The error code.
    /// </summary>
    [JsonPropertyName("errorCode")]
    public required ErrorCodeBatchPutAssetPropertyError ErrorCode
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The associated error message.
    /// </summary>
    [JsonPropertyName("errorMessage")]
    public required string ErrorMessage
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of timestamps for each error, if any.
    /// </summary>
    [JsonPropertyName("timestamps")]
    public required IReadOnlyList<TimeInNanos> Timestamps
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BatchPutAssetPropertyError? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ErrorCode.ValueEquals(other.ErrorCode)
            && ErrorMessage.ValueEquals(other.ErrorMessage)
            && Timestamps.ValueEquals(other.Timestamps)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ErrorCode);
        hash.AddValue(ErrorMessage);
        hash.AddValue(Timestamps);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
