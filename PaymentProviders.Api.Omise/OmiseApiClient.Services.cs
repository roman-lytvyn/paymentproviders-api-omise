using PaymentProviders.Api.Omise.Services;
using PaymentProviders.Api.Omise.Transport;

namespace PaymentProviders.Api.Omise;

public sealed partial class OmiseApiClient
{
    public AccountService Account { get; private set; } = null!;

    public BalanceService Balance { get; private set; } = null!;

    public CapabilityService Capability { get; private set; } = null!;

    public CardsService Cards { get; private set; } = null!;

    public ChargesService Charges { get; private set; } = null!;

    public LinksService Links { get; private set; } = null!;

    public CustomersService Customers { get; private set; } = null!;

    public DisputesService Disputes { get; private set; } = null!;

    public DocumentsService Documents { get; private set; } = null!;

    public EventsService Events { get; private set; } = null!;

    public ForexService Forex { get; private set; } = null!;

    public OccurrencesService Occurrences { get; private set; } = null!;

    public ReceiptsService Receipts { get; private set; } = null!;

    public RecipientsService Recipients { get; private set; } = null!;

    public RefundsService Refunds { get; private set; } = null!;

    public SchedulesService Schedules { get; private set; } = null!;

    public SearchService Search { get; private set; } = null!;

    public SourcesService Sources { get; private set; } = null!;

    public TokensService Tokens { get; private set; } = null!;

    public TransactionsService Transactions { get; private set; } = null!;

    public TransferSchedulesService TransferSchedules { get; private set; } = null!;

    public TransfersService Transfers { get; private set; } = null!;

    private void CreateServices(OmiseTransport transport)
    {
        Account = new AccountService(transport);
        Balance = new BalanceService(transport);
        Capability = new CapabilityService(transport);
        Cards = new CardsService(transport);
        Charges = new ChargesService(transport);
        Links = new LinksService(transport);
        Customers = new CustomersService(transport);
        Disputes = new DisputesService(transport);
        Documents = new DocumentsService(transport);
        Events = new EventsService(transport);
        Forex = new ForexService(transport);
        Occurrences = new OccurrencesService(transport);
        Receipts = new ReceiptsService(transport);
        Recipients = new RecipientsService(transport);
        Refunds = new RefundsService(transport);
        Schedules = new SchedulesService(transport);
        Search = new SearchService(transport);
        Sources = new SourcesService(transport);
        Tokens = new TokensService(transport);
        Transactions = new TransactionsService(transport);
        TransferSchedules = new TransferSchedulesService(transport);
        Transfers = new TransfersService(transport);
    }
}
