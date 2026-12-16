using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json;
using PaymentProviders.Api.Omise.Models;
using PaymentProviders.Api.Omise.Webhooks;

namespace PaymentProviders.Api.Omise.IntegrationTests;

/// <summary>
/// Webhooks need no inbox for these tests: every event Omise would deliver is also kept in the events API. Each test
/// triggers real events, reads them back from the events API, and runs them through the webhook reader and the
/// signature check the way a delivery would be handled.
/// </summary>
public class WebhookEventsTests : TestsBase
{
	private static readonly TimeSpan Wait = TimeSpan.FromSeconds(90);

	[Test]
	public async Task Charge_RaisesItsEvents()
	{
		var charge = await ChargeCardAsync(capture: false);
		Ok(await Api.Charges.CaptureAsync(charge.Id!));
		Ok(await Api.Charges.UpdateAsync(charge.Id!, new ChargesUpdateRequest { Description = "updated by the tests" }));
		var refund = Ok(await Api.Refunds.CreateAsync(charge.Id!, new RefundsCreateRequest { Amount = 10000 }));
		var reversed = await ChargeCardAsync(capture: false);
		Ok(await Api.Charges.ReverseAsync(reversed.Id!));

		await AssertRaisedAsync(OmiseEventKeys.ChargeCreate, charge.Id!);
		await AssertRaisedAsync(OmiseEventKeys.ChargeCapture, charge.Id!);
		await AssertRaisedAsync(OmiseEventKeys.ChargeUpdate, charge.Id!);
		await AssertRaisedAsync(OmiseEventKeys.RefundCreate, refund.Id!);
		await AssertRaisedAsync(OmiseEventKeys.ChargeReverse, reversed.Id!);
	}

	[Test]
	public async Task SourceCharge_RaisesCompleteAndExpire()
	{
		var paid = await ChargeSourceAsync(SourcesCreateRequestType.Promptpay);
		Ok(await Api.Charges.MarkAsPaidAsync(paid.Id!));
		var expired = await ChargeSourceAsync(SourcesCreateRequestType.AlipayCn);
		Ok(await Api.Charges.ExpireAsync(expired.Id!));

		await AssertRaisedAsync(OmiseEventKeys.ChargeComplete, paid.Id!);
		await AssertRaisedAsync(OmiseEventKeys.ChargeExpire, expired.Id!);
	}

	[Test]
	public async Task Schedule_RaisesCreateAndDestroy()
	{
		var customer = Ok(await Api.Customers.CreateAsync(new CustomersCreateRequest { Card = await CardTokenAsync(), Email = "jane.doe@example.com" }));
		var schedule = Ok(await Api.Schedules.CreateAsync(new SchedulesCreateRequest
		{
			Every = 1,
			Period = SchedulesCreateRequestPeriod.Month,
			StartDate = DateTime.UtcNow.AddDays(1).ToString("yyyy-MM-dd"),
			EndDate = DateTime.UtcNow.AddYears(1).ToString("yyyy-MM-dd"),
			On = new SchedulesCreateRequestOn { DaysOfMonth = new List<long> { 1 } },
			Charge = new SchedulesCreateRequestCharge { Customer = customer.Id, Amount = 100000, Currency = "thb", Description = "created by the tests" }
		}));
		Ok(await Api.Schedules.DeleteAsync(schedule.Id!));
		Ok(await Api.Customers.DeleteAsync(customer.Id!));

		await AssertRaisedAsync(OmiseEventKeys.ScheduleCreate, schedule.Id!);
		await AssertRaisedAsync(OmiseEventKeys.ScheduleDestroy, schedule.Id!);
	}

	[Test]
	public async Task SentTransfer_RaisesSendAndPay()
	{
		var recipient = Ok(await Api.Recipients.CreateAsync(new RecipientsCreateRequest
		{
			Name = "Jane Doe",
			Email = "jane.doe@example.com",
			Type = RecipientsCreateRequestType.Individual,
			BankAccount = new RecipientsCreateRequestBankAccount { Brand = "bbl", Number = "1234567890", Name = "Jane Doe" }
		}));
		Ok(await Api.Recipients.VerifyAsync(recipient.Id!));
		var transfer = Ok(await Api.Transfers.CreateAsync(new TransfersCreateRequest { Amount = 100000, Recipient = recipient.Id }));
		Ok(await Api.Transfers.MarkAsSentAsync(transfer.Id!));
		Ok(await Api.Transfers.MarkAsPaidAsync(transfer.Id!));
		Ok(await Api.Recipients.DeleteAsync(recipient.Id!));

		await AssertRaisedAsync(OmiseEventKeys.TransferSend, transfer.Id!);
		await AssertRaisedAsync(OmiseEventKeys.TransferPay, transfer.Id!);
	}

	[Test]
	public async Task Customer_RaisesItsEvents()
	{
		var customer = Ok(await Api.Customers.CreateAsync(new CustomersCreateRequest { Card = await CardTokenAsync(), Email = "jane.doe@example.com" }));
		var cardId = customer.Cards!.Data![0].Id!;
		Ok(await Api.Customers.UpdateAsync(customer.Id!, new CustomersUpdateRequest { Description = "updated by the tests" }));
		Ok(await Api.Cards.UpdateAsync(customer.Id!, cardId, new CardsUpdateRequest { Name = "Jane Q Doe" }));
		Ok(await Api.Cards.DeleteAsync(customer.Id!, cardId));
		Ok(await Api.Customers.DeleteAsync(customer.Id!));

		await AssertRaisedAsync(OmiseEventKeys.CustomerCreate, customer.Id!);
		await AssertRaisedAsync(OmiseEventKeys.CustomerUpdate, customer.Id!);
		await AssertRaisedAsync(OmiseEventKeys.CustomerUpdateCard, customer.Id!);
		await AssertRaisedAsync(OmiseEventKeys.CardUpdate, cardId);
		await AssertRaisedAsync(OmiseEventKeys.CardDestroy, cardId);
		await AssertRaisedAsync(OmiseEventKeys.CustomerDestroy, customer.Id!);
	}

	[Test]
	public async Task Recipient_RaisesItsEvents()
	{
		var recipient = Ok(await Api.Recipients.CreateAsync(new RecipientsCreateRequest
		{
			Name = "Jane Doe",
			Email = "jane.doe@example.com",
			Type = RecipientsCreateRequestType.Individual,
			BankAccount = new RecipientsCreateRequestBankAccount { Brand = "bbl", Number = "1234567890", Name = "Jane Doe" }
		}));
		Ok(await Api.Recipients.UpdateAsync(recipient.Id!, new RecipientsUpdateRequest { Description = "updated by the tests" }));
		Ok(await Api.Recipients.VerifyAsync(recipient.Id!));
		var transfer = Ok(await Api.Transfers.CreateAsync(new TransfersCreateRequest { Amount = 100000, Recipient = recipient.Id }));
		Ok(await Api.Transfers.DeleteAsync(transfer.Id!));
		Ok(await Api.Recipients.DeleteAsync(recipient.Id!));

		await AssertRaisedAsync(OmiseEventKeys.RecipientCreate, recipient.Id!);
		await AssertRaisedAsync(OmiseEventKeys.RecipientUpdate, recipient.Id!);
		await AssertRaisedAsync(OmiseEventKeys.RecipientVerify, recipient.Id!);
		await AssertRaisedAsync(OmiseEventKeys.TransferCreate, transfer.Id!);
		await AssertRaisedAsync(OmiseEventKeys.TransferDestroy, transfer.Id!);
		await AssertRaisedAsync(OmiseEventKeys.RecipientDestroy, recipient.Id!);
	}

	[Test]
	public async Task Dispute_RaisesItsEvents()
	{
		var charge = await ChargeCardAsync();
		var dispute = Ok(await Api.Disputes.CreateForChargeAsync(charge.Id!));
		Ok(await Api.Disputes.UpdateAsync(dispute.Id!, new DisputesUpdateRequest { Message = "The goods were delivered." }));
		Ok(await Api.Disputes.CloseAsync(dispute.Id!, new DisputesCloseRequest { Status = DisputesCloseRequestStatus.Won }));

		await AssertRaisedAsync(OmiseEventKeys.DisputeCreate, dispute.Id!);
		await AssertRaisedAsync(OmiseEventKeys.DisputeUpdate, dispute.Id!);
		await AssertRaisedAsync(OmiseEventKeys.DisputeClose, dispute.Id!);
	}

	private static async Task AssertRaisedAsync(string key, string objectId)
	{
		var raised = await FindAsync(key, objectId);

		var body = JsonConvert.SerializeObject(raised);
		var secret = Convert.ToBase64String(RandomNumberGenerator.GetBytes(24));
		var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString();
		using var hmac = new HMACSHA256(Convert.FromBase64String(secret));
		var signature = string.Concat(hmac.ComputeHash(Encoding.UTF8.GetBytes(timestamp + "." + body)).Select(b => b.ToString("x2")));

		Assert.That(new OmiseWebhookVerifier(secret).Verify(body, signature, timestamp), Is.True, key);
		var parsed = OmiseWebhookReader.Parse(body);
		Assert.That(parsed.Key, Is.EqualTo(key));
		Assert.That(parsed.Data!.Id, Is.EqualTo(objectId));
	}

	private static async Task<OmiseEvent> FindAsync(string key, string objectId)
	{
		var until = DateTime.UtcNow + Wait;
		while (true)
		{
			var list = Ok(await Api.Events.ListAsync(new EventsListOptions { Limit = 100, Order = EventsListOrder.ReverseChronological }));
			var found = list.Data!.FirstOrDefault(e => e.Key == key && e.Data?.Id == objectId);
			if (found != null)
				return found;
			if (DateTime.UtcNow > until)
				Assert.Fail($"No {key} event for {objectId} appeared in the events API.");
			await Task.Delay(TimeSpan.FromSeconds(3));
		}
	}
}
