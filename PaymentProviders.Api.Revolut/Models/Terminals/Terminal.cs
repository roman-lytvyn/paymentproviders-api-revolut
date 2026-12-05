using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>Represents a Revolut Terminal device.</summary>
public class Terminal
{
    /// <summary>The unique identifier of the terminal.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The name of the terminal device.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The hardware type/model of the terminal device.</summary>
    /// <seealso cref="TerminalType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>The serial number of the terminal device.</summary>
    [JsonProperty("serial_number")]
    public string? SerialNumber { get; set; }

    /// <summary>The current battery level of the terminal as a percentage (0-100).</summary>
    [JsonProperty("battery_level")]
    public long? BatteryLevel { get; set; }

    /// <summary>Indicates whether the terminal is currently online and connected. Value - Description; <c>true</c> - Terminal is online and available; <c>false</c> - Terminal is offline;</summary>
    [JsonProperty("online")]
    public bool? Online { get; set; }

    /// <summary>The date and time when the terminal was last seen online.</summary>
    [JsonProperty("last_online_at")]
    public string? LastOnlineAt { get; set; }

    /// <summary>The unique identifier of the Revolut app installed on the terminal, assigned during device pairing. Only returned for Newland terminal types.</summary>
    [JsonProperty("device_id")]
    public string? DeviceId { get; set; }
}
