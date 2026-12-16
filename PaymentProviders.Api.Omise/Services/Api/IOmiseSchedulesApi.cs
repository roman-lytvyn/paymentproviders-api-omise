using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Omise.Models;
using Refit;

namespace PaymentProviders.Api.Omise.Services.Api;

internal interface IOmiseSchedulesApi
{
    [Get("/schedules")]
    Task<ApiResponse<ScheduleList>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/schedules")]
    Task<ApiResponse<Schedule>> Create([Body] SchedulesCreateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/schedules/{id}")]
    Task<ApiResponse<Schedule>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/schedules/{id}")]
    Task<ApiResponse<Schedule>> Delete(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/customers/{id}/schedules")]
    Task<ApiResponse<ScheduleList>> ListForCustomer(string id, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/recipients/{id}/schedules")]
    Task<ApiResponse<ScheduleList>> ListForRecipient(string id, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
