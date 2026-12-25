using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>Object containing information about a customer. If you have it, we strongly advise providing at least either <c>id</c>, <c>phone</c>, or <c>email</c>. Using the Customers operations, you can manage customer instances. The following behaviours apply to different use cases: Use case - API behavior; Existing customer - If <c>id</c> was provided, we ignore other customer details and associate the customer with the order. If either <c>email</c>, <c>phone</c>, or <c>full_name</c> was provided (without an existing customer's <c>id</c>), we always create a new customer, irrespective of another, existing customer object having the same details; New customer - If either <c>email</c>, <c>phone</c>, or <c>full_name</c> was provided, we create a new customer, irrespective of another customer object having the same details. If <c>id</c> of a non-existent customer was provided, we return a <c>404</c> error, irrespective of other details provided; To avoid unintentional duplication of customer records, search for an existing customer by email or phone using the List customers endpoint first, then provide <c>customer.id</c> in the order. A <c>customer</c> with an <c>email</c> is only necessary if you want to save the customer's payment details with the Revolut Checkout Widget, or accept Revolut Pay payments with a card payment source. For one-off payments — including card payments and Revolut Pay payments made with the customer's Revolut account balance — you don't need a <c>customer</c> object or an <c>email</c>: for Revolut Pay account payments, the customer's Revolut profile email is used automatically. If you accept card payments with the Revolut Checkout Widget, the widget still collects the customer's name and email in its payment flow, even for one-off payments.</summary>
public class CustomerV2
{
    /// <summary>Permanent ID of a customer used to retrieve, update, delete a customer. This ID can also be used to link customer to an order. If you provide the customer's ID during order creation, no other customer data is required, they will be parsed automatically from the referenced customer object.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The full name of the customer.</summary>
    [JsonProperty("full_name")]
    public string? FullName { get; set; }

    /// <summary>The phone number of the customer in E.164 format.</summary>
    [JsonProperty("phone")]
    public string? Phone { get; set; }

    /// <summary>The email address of the customer.</summary>
    [JsonProperty("email")]
    public string? Email { get; set; }

    /// <summary>The birth date of the customer.</summary>
    [JsonProperty("date_of_birth")]
    public string? DateOfBirth { get; set; }
}
