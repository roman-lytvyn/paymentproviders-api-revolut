using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Revolut.Models;
using Refit;

namespace PaymentProviders.Api.Revolut.Services.Api;

internal interface IRevolutApplePayDomainsApi
{
    [Post("/api/apple-pay/domains/register")]
    Task<ApiResponse<string>> Register([Body] ApplePayDomainsRegisterRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/apple-pay/domains/unregister")]
    Task<ApiResponse<string>> Unregister([Body] ApplePayDomainsUnregisterRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
