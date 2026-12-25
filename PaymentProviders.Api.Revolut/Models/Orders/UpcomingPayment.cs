using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>Object containing information about upcoming payments associated with the order.</summary>
public class UpcomingPayment
{
    /// <summary>The date and time in ISO 8601 format when the upcoming payment is scheduled to be executed.</summary>
    [JsonProperty("date")]
    public string? Date { get; set; }

    /// <summary>The unique ID of the customer's payment method used to complete the scheduled payment. For more information about operations related to customer's payment methods, see: - Retrieve payment method list of a customer - Retrieve a customer's payment method - Update a customer's payment method - Delete a customer's payment method</summary>
    [JsonProperty("payment_method_id")]
    public string? PaymentMethodId { get; set; }
}
