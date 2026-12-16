namespace PaymentProviders.Api.Omise.IntegrationTests;

public class CustomersAndRecipientsTests : TestsBase
{
	[Test]
	public async Task Customer_IsCreatedUpdatedListedAndDeleted()
	{
		var customer = Ok(await Api.Customers.CreateAsync(new CustomersCreateRequest { Email = "jane.doe@example.com", Description = Unique("customer") }));

		var updated = Ok(await Api.Customers.UpdateAsync(customer.Id!, new CustomersUpdateRequest { Description = "updated by the tests" }));
		Assert.That(updated.Description, Is.EqualTo("updated by the tests"));

		Assert.That(Ok(await Api.Customers.GetAsync(customer.Id!)).Id, Is.EqualTo(customer.Id));
		Assert.That(Ok(await Api.Customers.ListAsync(new CustomersListOptions { Limit = 5 })).Data, Is.Not.Empty);

		Ok(await Api.Customers.DeleteAsync(customer.Id!));
		Assert.That((int)(await Api.Customers.GetAsync(customer.Id!)).StatusCode, Is.EqualTo(404).Or.EqualTo(200));
	}

	[Test]
	public async Task Customer_WithAnUnknownCardToken_IsRefused()
	{
		Refused(await Api.Customers.CreateAsync(new CustomersCreateRequest { Card = "tokn_test_unknown", Email = "jane.doe@example.com" }));
	}

	[Test]
	public async Task CustomerCard_IsAttachedReadUpdatedAndDeleted()
	{
		var customer = Ok(await Api.Customers.CreateAsync(new CustomersCreateRequest { Card = await CardTokenAsync(), Email = "jane.doe@example.com" }));
		try
		{
			var cards = Ok(await Api.Cards.ListAsync(customer.Id!));
			Assert.That(cards.Data, Is.Not.Empty);
			var cardId = cards.Data![0].Id!;

			Assert.That(Ok(await Api.Cards.GetAsync(customer.Id!, cardId)).Id, Is.EqualTo(cardId));

			var updated = Ok(await Api.Cards.UpdateAsync(customer.Id!, cardId, new CardsUpdateRequest { Name = "Jane Q Doe" }));
			Assert.That(updated.Name, Is.EqualTo("Jane Q Doe"));

			Ok(await Api.Cards.DeleteAsync(customer.Id!, cardId));
		}
		finally
		{
			await Api.Customers.DeleteAsync(customer.Id!);
		}
	}

	[Test]
	public async Task Recipient_IsCreatedUpdatedListedAndDeleted()
	{
		var recipient = Ok(await Api.Recipients.CreateAsync(new RecipientsCreateRequest
		{
			Name = "Jane Doe",
			Email = "jane.doe@example.com",
			Type = RecipientsCreateRequestType.Individual,
			BankAccount = new RecipientsCreateRequestBankAccount { Brand = "bbl", Number = "1234567890", Name = "Jane Doe" }
		}));
		try
		{
			var updated = Ok(await Api.Recipients.UpdateAsync(recipient.Id!, new RecipientsUpdateRequest { Description = "updated by the tests" }));
			Assert.That(updated.Description, Is.EqualTo("updated by the tests"));

			Assert.That(Ok(await Api.Recipients.GetAsync(recipient.Id!)).Id, Is.EqualTo(recipient.Id));
			Assert.That(Ok(await Api.Recipients.ListAsync()).Data, Is.Not.Empty);
			Ok(await Api.Schedules.ListForRecipientAsync(recipient.Id!));
		}
		finally
		{
			Ok(await Api.Recipients.DeleteAsync(recipient.Id!));
		}
	}

	[Test]
	public async Task Schedule_IsCreatedReadListedAndDeleted()
	{
		var customer = Ok(await Api.Customers.CreateAsync(new CustomersCreateRequest { Card = await CardTokenAsync(), Email = "jane.doe@example.com" }));
		try
		{
			var created = await Api.Schedules.CreateAsync(new SchedulesCreateRequest
			{
				Every = 1,
				Period = SchedulesCreateRequestPeriod.Month,
				StartDate = DateTime.UtcNow.AddDays(1).ToString("yyyy-MM-dd"),
				EndDate = DateTime.UtcNow.AddYears(1).ToString("yyyy-MM-dd"),
				On = new SchedulesCreateRequestOn { DaysOfMonth = new List<long> { 1 } },
				Charge = new SchedulesCreateRequestCharge { Customer = customer.Id, Amount = 100000, Currency = "thb", Description = "created by the tests" }
			});
			var schedule = Ok(created);

			Assert.That(Ok(await Api.Schedules.GetAsync(schedule.Id!)).Id, Is.EqualTo(schedule.Id));
			Assert.That(Ok(await Api.Schedules.ListAsync()).Data, Is.Not.Empty);
			Ok(await Api.Occurrences.ListForScheduleAsync(schedule.Id!));

			Ok(await Api.Schedules.DeleteAsync(schedule.Id!));
		}
		finally
		{
			await Api.Customers.DeleteAsync(customer.Id!);
		}
	}

	[Test]
	public async Task Schedules_AreListedForACustomer()
	{
		var customer = Ok(await Api.Customers.CreateAsync(new CustomersCreateRequest { Email = "jane.doe@example.com" }));
		try
		{
			Assert.That(Ok(await Api.Schedules.ListForCustomerAsync(customer.Id!)).Data, Is.Empty);
			Ok(await Api.Schedules.ListAsync());
		}
		finally
		{
			await Api.Customers.DeleteAsync(customer.Id!);
		}
	}
}
