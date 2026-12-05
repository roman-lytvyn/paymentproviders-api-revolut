using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>A single line item in an order, describing a product or service with its quantity and price details.</summary>
public class LineItem
{
    /// <summary>Name of the line item.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>Type of the line item.</summary>
    /// <seealso cref="LineItemType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>Object representing the quantity details of a line item, including the amount and its associated unit of measurement.</summary>
    [JsonProperty("quantity")]
    public Quantity? Quantity { get; set; }

    /// <summary>The unit price of the line item.</summary>
    [JsonProperty("unit_price_amount")]
    public long? UnitPriceAmount { get; set; }

    /// <summary>The total amount to be paid for the line item, including taxes and discounts.</summary>
    [JsonProperty("total_amount")]
    public long? TotalAmount { get; set; }

    /// <summary>Unique identifier of line item in the merchant's system.</summary>
    [JsonProperty("external_id")]
    public string? ExternalId { get; set; }

    /// <summary>A list of discounts applied to the line item. Each discount should be subtracted from the total amount payable for the item.</summary>
    [JsonProperty("discounts")]
    public List<Discount>? Discounts { get; set; }

    /// <summary>A list of taxes applied to the line item. Each tax should be added to the total amount payable for the item.</summary>
    [JsonProperty("taxes")]
    public List<Tax>? Taxes { get; set; }

    /// <summary>A list of URLs pointing to images related to the line item. These images can provide visual details or representations of the item.</summary>
    [JsonProperty("image_urls")]
    public List<string>? ImageUrls { get; set; }

    /// <summary>Description of the line item.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>An HTTP/HTTPS URL that links to more information about the line item, such as a product page or details. Restrictions: - Must be a valid URI as defined by RFC 3986 - URI scheme is required and must be either <c>http</c> or <c>https</c> - URI host is required and cannot be <c>localhost</c> or an IP address - Max length: <c>2000</c> - Reserved or invalid characters must be percent-encoded (for example, use <c>%20</c> instead of a space)</summary>
    [JsonProperty("url")]
    public string? Url { get; set; }
}
