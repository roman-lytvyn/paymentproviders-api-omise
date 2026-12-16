using System;
using System.Net.Http;
using PaymentProviders.Api.Omise.Services.Api;
using Refit;

namespace PaymentProviders.Api.Omise.Transport;

internal sealed partial class OmiseTransport
{
    internal IOmiseAccountApi AccountApi { get; private set; } = null!;
    internal IOmiseBalanceApi BalanceApi { get; private set; } = null!;
    internal IOmiseCapabilityApi CapabilityApi { get; private set; } = null!;
    internal IOmiseCardsApi CardsApi { get; private set; } = null!;
    internal IOmiseChargesApi ChargesApi { get; private set; } = null!;
    internal IOmiseLinksApi LinksApi { get; private set; } = null!;
    internal IOmiseCustomersApi CustomersApi { get; private set; } = null!;
    internal IOmiseDisputesApi DisputesApi { get; private set; } = null!;
    internal IOmiseDocumentsApi DocumentsApi { get; private set; } = null!;
    internal IOmiseEventsApi EventsApi { get; private set; } = null!;
    internal IOmiseForexApi ForexApi { get; private set; } = null!;
    internal IOmiseOccurrencesApi OccurrencesApi { get; private set; } = null!;
    internal IOmiseReceiptsApi ReceiptsApi { get; private set; } = null!;
    internal IOmiseRecipientsApi RecipientsApi { get; private set; } = null!;
    internal IOmiseRefundsApi RefundsApi { get; private set; } = null!;
    internal IOmiseSchedulesApi SchedulesApi { get; private set; } = null!;
    internal IOmiseSearchApi SearchApi { get; private set; } = null!;
    internal IOmiseSourcesApi SourcesApi { get; private set; } = null!;
    internal IOmiseTokensApi TokensApi { get; private set; } = null!;
    internal IOmiseTransactionsApi TransactionsApi { get; private set; } = null!;
    internal IOmiseTransferSchedulesApi TransferSchedulesApi { get; private set; } = null!;
    internal IOmiseTransfersApi TransfersApi { get; private set; } = null!;

    private void CreateApis(Func<string, HttpClient> client, RefitSettings refitSettings)
    {
        AccountApi = RestService.For<IOmiseAccountApi>(client("default"), refitSettings);
        BalanceApi = RestService.For<IOmiseBalanceApi>(client("default"), refitSettings);
        CapabilityApi = RestService.For<IOmiseCapabilityApi>(client("default"), refitSettings);
        CardsApi = RestService.For<IOmiseCardsApi>(client("default"), refitSettings);
        ChargesApi = RestService.For<IOmiseChargesApi>(client("default"), refitSettings);
        LinksApi = RestService.For<IOmiseLinksApi>(client("default"), refitSettings);
        CustomersApi = RestService.For<IOmiseCustomersApi>(client("default"), refitSettings);
        DisputesApi = RestService.For<IOmiseDisputesApi>(client("default"), refitSettings);
        DocumentsApi = RestService.For<IOmiseDocumentsApi>(client("default"), refitSettings);
        EventsApi = RestService.For<IOmiseEventsApi>(client("default"), refitSettings);
        ForexApi = RestService.For<IOmiseForexApi>(client("default"), refitSettings);
        OccurrencesApi = RestService.For<IOmiseOccurrencesApi>(client("default"), refitSettings);
        ReceiptsApi = RestService.For<IOmiseReceiptsApi>(client("default"), refitSettings);
        RecipientsApi = RestService.For<IOmiseRecipientsApi>(client("default"), refitSettings);
        RefundsApi = RestService.For<IOmiseRefundsApi>(client("default"), refitSettings);
        SchedulesApi = RestService.For<IOmiseSchedulesApi>(client("default"), refitSettings);
        SearchApi = RestService.For<IOmiseSearchApi>(client("default"), refitSettings);
        SourcesApi = RestService.For<IOmiseSourcesApi>(client("default"), refitSettings);
        TokensApi = RestService.For<IOmiseTokensApi>(client("default"), refitSettings);
        TransactionsApi = RestService.For<IOmiseTransactionsApi>(client("default"), refitSettings);
        TransferSchedulesApi = RestService.For<IOmiseTransferSchedulesApi>(client("default"), refitSettings);
        TransfersApi = RestService.For<IOmiseTransfersApi>(client("default"), refitSettings);
    }
}
