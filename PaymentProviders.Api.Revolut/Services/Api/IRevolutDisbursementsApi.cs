using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Revolut.Models;
using Refit;

namespace PaymentProviders.Api.Revolut.Services.Api;

internal interface IRevolutDisbursementsApi
{
    [Get("/api/disbursements")]
    Task<ApiResponse<Disbursements>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/disbursements")]
    Task<ApiResponse<Disbursement>> Create([Body] DisbursementCreation request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/disbursements/{disbursementId}")]
    Task<ApiResponse<Disbursement>> Get(string disbursementId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/disbursements/refunds/{disbursementRefundId}")]
    Task<ApiResponse<DisbursementRefund>> GetRefund(string disbursementRefundId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/cards/details")]
    Task<ApiResponse<CardDetails>> CheckCardDetails([Body] CardDetailsRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
