namespace PaymentProviders.Api.Omise.IntegrationTests;

public class AccountAndCardsTests : TestsBase
{
	[Test]
	public async Task Account_IsReadable()
	{
		var account = Ok(await Api.Account.GetAsync());

		Assert.That(account.Id, Is.Not.Empty);
	}

	[Test]
	public async Task Account_IsUpdatedWithItsCurrentSettings()
	{
		var account = Ok(await Api.Account.GetAsync());

		var updated = Ok(await Api.Account.UpdateAsync(new AccountUpdateRequest { ChainEnabled = account.ChainEnabled }));
		Assert.That(updated.ChainEnabled, Is.EqualTo(account.ChainEnabled));

		var versioned = Ok(await Api.Account.UpdateApiVersionAsync(new AccountUpdateApiVersionRequest { ApiVersion = account.ApiVersion }));
		Assert.That(versioned.ApiVersion, Is.EqualTo(account.ApiVersion));
	}

	[Test]
	public async Task Balance_IsReadable()
	{
		var balance = Ok(await Api.Balance.GetAsync());

		Assert.That(balance.Currency, Is.Not.Empty);
	}

	[Test]
	public async Task Capability_ListsPaymentMethods()
	{
		var capability = Ok(await Api.Capability.GetAsync());

		Assert.That(capability.Location, Is.Not.Empty);
	}

	[Test]
	public async Task Forex_ReturnsARate()
	{
		var forex = Ok(await Api.Forex.GetAsync("usd"));

		Assert.That(forex.Rate, Is.GreaterThan(0));
	}

	[Test]
	public async Task Token_IsCreatedAndRead()
	{
		var id = await CardTokenAsync();

		var token = Ok(await Api.Tokens.GetAsync(id));

		Assert.That(token.Card!.LastDigits, Is.EqualTo("4242"));
	}

	[Test]
	public async Task Source_IsCreatedAndRead()
	{
		var source = Ok(await Api.Sources.CreateAsync(new SourcesCreateRequest { Type = "promptpay", Amount = 100000, Currency = "thb" }));

		var read = Ok(await Api.Sources.GetAsync(source.Id!));

		Assert.That(read.Type, Is.EqualTo("promptpay"));
	}

	[Test]
	public async Task Source_WithoutAnAmount_IsRefused()
	{
		Refused(await Api.Sources.CreateAsync(new SourcesCreateRequest { Type = "promptpay", Currency = "thb" }));
	}

	[Test]
	public async Task Transactions_AreListedAndRead()
	{
		await ChargeCardAsync();

		var list = Ok(await Api.Transactions.ListAsync());
		Assert.That(list.Data, Is.Not.Empty);

		var transaction = Ok(await Api.Transactions.GetAsync(list.Data![0].Id!));
		Assert.That(transaction.Id, Is.EqualTo(list.Data[0].Id));
	}

	[Test]
	public async Task Search_FindsCharges()
	{
		Ok(await Api.Search.RunAsync("charge", new SearchRunOptions { PerPage = 1 }));
	}

	[Test]
	public async Task Events_AreListedAndRead()
	{
		var charge = await ChargeCardAsync();

		var events = Ok(await Api.Events.ListAsync());
		Assert.That(events.Data, Is.Not.Empty);
		Assert.That(Ok(await Api.Events.GetAsync(events.Data![0].Id!)).Id, Is.EqualTo(events.Data[0].Id));

		Ok(await Api.Events.ListForChargeAsync(charge.Id!));
	}
}
