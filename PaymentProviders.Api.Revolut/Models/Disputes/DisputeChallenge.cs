using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>A dispute challenge response submitted by the merchant, including reason, comment, and supporting evidence.</summary>
public class DisputeChallenge
{
    /// <summary>The reason for challenging the dispute.</summary>
    /// <seealso cref="DisputeChallengeReason"/>
    [JsonProperty("reason")]
    public string? Reason { get; set; }

    /// <summary>Additional explanation or comment for the challenge, if needed.</summary>
    [JsonProperty("comment")]
    public string? Comment { get; set; }

    /// <summary>A list of IDs of previously uploaded evidence files to associate with this challenge. Each evidence ID can only be used for a single challenge. This means, that evidences already assigned to a challenge cannot be reused for other challenges.</summary>
    [JsonProperty("evidences")]
    public List<string>? Evidences { get; set; }
}
