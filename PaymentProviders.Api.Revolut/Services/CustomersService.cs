using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Revolut.Models;
using PaymentProviders.Api.Revolut.Transport;

namespace PaymentProviders.Api.Revolut.Services;

public sealed partial class CustomersService
{
    private readonly RevolutTransport _transport;

    internal CustomersService(RevolutTransport transport) => _transport = transport;

    /// <summary>Retrieve a customer list. Get a paginated list of your customer profiles. Filtering - Pagination; Filter the customers that you want to retrieve, for example, only retrieve customers created within a specific date range. Parameters used for filtering: <c>from</c> <c>to</c> - View customers without loading all of them at once, for example, return a specified number of customers per page. Parameters used for pagination: <c>limit</c> <c>page_token</c> ; To paginate through all results: 1. Make an initial request with the desired <c>limit</c> and any filter parameters. 1. If more results are available, the response includes a <c>next_page_token</c>. 1. Pass <c>next_page_token</c> as <c>page_token</c> in your next request, keeping all other parameters unchanged. 1. Repeat until <c>next_page_token</c> is no longer present in the response.</summary>
    public Task<RevolutResponse<Customers>> ListAsync(CustomersListOptions? options = null, RevolutRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomersApi.List(RevolutQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Create a customer. Create a <c>customer</c> object. You only need a <c>customer</c> with an <c>email</c> if you want to save payment details with the Revolut Checkout Widget, or accept Revolut Pay payments with a card payment source. For one-off payments — including card payments and Revolut Pay payments made with the customer's Revolut account balance — you don't need a <c>customer</c> object or an <c>email</c> in the order: for Revolut Pay account payments, the customer's Revolut profile email is used automatically. If you accept card payments with the Revolut Checkout Widget, the widget still collects the customer's name and email in its payment flow — in the pop-up, or through <c>createCardField()</c> / <c>submit()</c> with the card field — even for one-off payments. This doesn't change the order-level requirements above: see the card field guide. The API does not prevent creating multiple customers with the same email address or phone number. This can be intentional, for example, to maintain separate customer records per storefront or brand under the same account. To avoid unintentional duplicates, search for existing customers by email or phone using the List customers endpoint before creating a new one. Save payment methods If you wish to save a customer's payment details using any of the available payment methods on the Revolut Checkout Widget (Revolut Pay, Card payments), you need to meet one of the following requirements: - [ ] Have a customer object with <c>email</c> and assign it to the order by providing <c>customer.id</c> - [ ] Create a new customer with, at least, <c>customer.email</c> during order creation For more information, see: Charge a customer's saved payment method. AFT processing requirements For merchants in the following industries, <c>full_name</c> and <c>date_of_birth</c> are required for Account Funding Transaction (AFT) processing: Industry - Required fields; Crypto - <c>full_name</c>, <c>date_of_birth</c>; Financial Institutions - <c>full_name</c>, <c>date_of_birth</c>; Stored Value / Wallets - <c>full_name</c>, <c>date_of_birth</c>;</summary>
    public Task<RevolutResponse<CustomerCreated>> CreateAsync(CustomerCreationV2? request = null, RevolutRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomersApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieve a customer. Get the information about a specific customer, including their saved payment methods.</summary>
    public Task<RevolutResponse<CustomerV3>> GetAsync(string customerId, RevolutRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomersApi.Get(customerId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Update a customer. Update the attributes of a specific customer. All request body fields are optional. Only the fields provided will be updated. AFT processing requirements For merchants in the following industries, <c>full_name</c> and <c>date_of_birth</c> are required for Account Funding Transaction (AFT) processing: Industry - Required fields; Crypto - <c>full_name</c>, <c>date_of_birth</c>; Financial Institutions - <c>full_name</c>, <c>date_of_birth</c>; Stored Value / Wallets - <c>full_name</c>, <c>date_of_birth</c>;</summary>
    public Task<RevolutResponse<CustomerV3>> UpdateAsync(string customerId, CustomerUpdateV2? request = null, RevolutRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomersApi.Update(customerId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Delete a customer. Delete the profile of a specific customer.</summary>
    public Task<RevolutResponse> DeleteAsync(string customerId, RevolutRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.CustomersApi.Delete(customerId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieve payment method list of a customer. Retrieve all the saved payment methods for a specific customer. This can be useful in the following example cases: - To show what payment information is stored for the customer. - To try a different payment method if the first payment method fails when a recurring transaction occurs.</summary>
    public Task<RevolutResponse<CustomerPaymentMethodsV2>> ListPaymentMethodsAsync(string customerId, CustomersListPaymentMethodsOptions? options = null, RevolutRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomersApi.ListPaymentMethods(customerId, RevolutQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieve a customer's payment method. Retrieve the information of a specific saved payment method for a customer.</summary>
    public Task<RevolutResponse<PaymentMethodV4>> GetPaymentMethodAsync(string customerId, string paymentMethodId, RevolutRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomersApi.GetPaymentMethod(customerId, paymentMethodId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Update a customer's payment method. Update the attributes of a specific saved payment method for a customer. Updating <c>saved_for</c> to <c>customer</c> is a one-way operation — you can't change it back to <c>merchant</c>. Once updated, this payment method can no longer be used for merchant-initiated transactions (MIT), for example, to charge recurring payments. It can only be used when the customer is on the checkout page. For more information, see: - Pay for an order - Charge a customer's saved payment method</summary>
    public Task<RevolutResponse<PaymentMethodV4>> UpdatePaymentMethodAsync(string customerId, string paymentMethodId, PaymentMethodUpdate? request = null, RevolutRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomersApi.UpdatePaymentMethod(customerId, paymentMethodId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Delete a customer's payment method. Delete a specific saved payment method. The payment method is completely removed from the customer's saved payment methods. To reuse a deleted payment method, direct your customer to the checkout page to save their card details again.</summary>
    public Task<RevolutResponse> DeletePaymentMethodAsync(string customerId, string paymentMethodId, RevolutRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.CustomersApi.DeletePaymentMethod(customerId, paymentMethodId, _transport.Headers(requestOptions), cancellationToken));
}
