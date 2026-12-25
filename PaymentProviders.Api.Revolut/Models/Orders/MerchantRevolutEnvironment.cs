using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>Environment object, indicating in which environment the payment was made. Only required if <c>initiator: customer</c>. Only <c>browser</c> is available at the moment.</summary>
public class MerchantRevolutEnvironment
{
    /// <summary>Type of environment where the payment was made.</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>Defines the offset to UTC in minutes.</summary>
    [JsonProperty("time_zone_utc_offset")]
    public long? TimeZoneUtcOffset { get; set; }

    /// <summary>The browser's available colour depth.</summary>
    [JsonProperty("color_depth")]
    public long? ColorDepth { get; set; }

    /// <summary>The browser's screen width in pixels.</summary>
    [JsonProperty("screen_width")]
    public long? ScreenWidth { get; set; }

    /// <summary>The browser's screen height in pixels.</summary>
    [JsonProperty("screen_height")]
    public long? ScreenHeight { get; set; }

    /// <summary>Indicates if the browser has Java enabled.</summary>
    [JsonProperty("java_enabled")]
    public bool? JavaEnabled { get; set; }

    /// <summary>Defines the width of the pop-up window where the authentication challenge appears.</summary>
    [JsonProperty("challenge_window_width")]
    public long? ChallengeWindowWidth { get; set; }

    /// <summary>The URL of the page where the payment was initiated.</summary>
    [JsonProperty("browser_url")]
    public string? BrowserUrl { get; set; }
}
