using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Omise.Models;
using PaymentProviders.Api.Omise.Transport;

namespace PaymentProviders.Api.Omise.Services;

public sealed partial class SchedulesService
{
    private readonly OmiseTransport _transport;

    internal SchedulesService(OmiseTransport transport) => _transport = transport;

    /// <summary>List schedules. Returns a list of charge and transfer schedules belonging to your account.</summary>
    public Task<OmiseResponse<ScheduleList>> ListAsync(SchedulesListOptions? options = null, OmiseRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SchedulesApi.List(OmiseQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Create a schedule. Creates and returns a new schedule. Note: From the Omise dashboard, you can upload data of multiple cards as a batch for multiple schedules to be created automatically.</summary>
    public Task<OmiseResponse<Schedule>> CreateAsync(SchedulesCreateRequest request, OmiseRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SchedulesApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieve a schedule. Returns the schedule matching :id.</summary>
    public Task<OmiseResponse<Schedule>> GetAsync(string id, OmiseRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SchedulesApi.Get(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Destroy a schedule. Destroys the schedule matching :id.</summary>
    public Task<OmiseResponse<Schedule>> DeleteAsync(string id, OmiseRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SchedulesApi.Delete(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>List charge schedules for customer. Returns a list of schedules belonging to customer matching :id.</summary>
    public Task<OmiseResponse<ScheduleList>> ListForCustomerAsync(string id, SchedulesListForCustomerOptions? options = null, OmiseRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SchedulesApi.ListForCustomer(id, OmiseQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>List transfer schedules for recipient. Returns a list of transfer schedules belonging to recipient matching :id.</summary>
    public Task<OmiseResponse<ScheduleList>> ListForRecipientAsync(string id, SchedulesListForRecipientOptions? options = null, OmiseRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SchedulesApi.ListForRecipient(id, OmiseQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));
}
