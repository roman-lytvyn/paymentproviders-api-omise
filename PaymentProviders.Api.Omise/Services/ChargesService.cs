using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Omise.Models;
using PaymentProviders.Api.Omise.Transport;

namespace PaymentProviders.Api.Omise.Services;

public sealed partial class ChargesService
{
    private readonly OmiseTransport _transport;

    internal ChargesService(OmiseTransport transport) => _transport = transport;

    /// <summary>Capture a charge. Capture a charge that has not yet been captured (parameter capture=false passed at charge creation). Posting to this endpoint after charge expiration (29 days for Japan) will result in an expired charge error. Any other issue processing capture will result in a failed capture error.</summary>
    public Task<OmiseResponse<Charge>> CaptureAsync(string id, ChargesCaptureRequest? request = null, OmiseRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ChargesApi.Capture(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>List charges. Returns a list of charges belonging to your account.</summary>
    public Task<OmiseResponse<ChargeList>> ListAsync(ChargesListOptions? options = null, OmiseRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ChargesApi.List(OmiseQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Create a charge. When creating a new charge, first create a token and then create a charge. Token creation is done by a client-side or server-side program, and charging is done by a server-side program (please do not implement charging on the client side). Successfully posting to this endpoint will either authorize a charge on a card (for later capture) or directly capture a charge from a card or source. In case the charge fails, this endpoint will either return one of several errors or else a charge with failure_code set to one of the following: failure_code Description confirmed_amount_mismatch Final amount from payment channel does not match original amount charged failed_fraud_check Card was marked as fraudulent. failed_processing General payment processing failure. insufficient_balance/insufficient_fund Insufficient funds in the account or the card has reached the credit limit. invalid_account_number/invalid_account Valid account for payment method not found. payment_cancelled Payment cancelled by payer. payment_rejected Payment rejected by issuer. expired_card Card is expired. stolen_or_lost_card Card stolen or lost. timeout Payment provider did not respond in time. When testing credit cards charges, you can make the API return the above responses using special test credit card numbers.</summary>
    public Task<OmiseResponse<Charge>> CreateAsync(ChargesCreateRequest request, OmiseRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ChargesApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Expire a pending charge. Set a charge that has not yet been authorized (status=pending) to expire. Supported by charges with the following source[type]: alipay_cn, alipay_hk, barcode_alipay, dana, gcash, kakaopay, paypay or touch_n_go.</summary>
    public Task<OmiseResponse<Charge>> ExpireAsync(string id, OmiseRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ChargesApi.Expire(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Mark a charge as failed. Mark a test charge as failed. Not supported by all payment methods.</summary>
    public Task<OmiseResponse<Charge>> MarkAsFailedAsync(string id, OmiseRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ChargesApi.MarkAsFailed(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Mark a charge as paid. Mark a test charge as paid. Not supported by all payment methods.</summary>
    public Task<OmiseResponse<Charge>> MarkAsPaidAsync(string id, OmiseRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ChargesApi.MarkAsPaid(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieve a charge. Returns the charge matching :id.</summary>
    public Task<OmiseResponse<Charge>> GetAsync(string id, OmiseRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ChargesApi.Get(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Update a charge. Update attributes for a charge.</summary>
    public Task<OmiseResponse<Charge>> UpdateAsync(string id, ChargesUpdateRequest? request = null, OmiseRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ChargesApi.Update(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Reverse a charge. Reverse a charge that has not yet been captured (parameter capture=false passed at charge creation).</summary>
    public Task<OmiseResponse<Charge>> ReverseAsync(string id, OmiseRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ChargesApi.Reverse(id, _transport.Headers(requestOptions), cancellationToken));
}
