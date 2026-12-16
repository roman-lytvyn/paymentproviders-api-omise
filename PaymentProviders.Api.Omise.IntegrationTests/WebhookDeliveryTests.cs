using PaymentProviders.Api.Omise.Webhooks;

namespace PaymentProviders.Api.Omise.IntegrationTests;

/// <summary>
/// Real events Omise sends for the objects the tests create. The webhook endpoint is a setting of the account, so it
/// must already point to a channel of the webhook inbox, see <see cref="WebhookInbox"/> and <see cref="OmiseTestConfig"/>.
/// Skipped when the inbox or the channel is not configured. When the webhook secret is configured, every delivery is
/// checked against its signature as well as read.
/// </summary>
public class WebhookDeliveryTests : TestsBase
{
	private static readonly TimeSpan Delivery = TimeSpan.FromMinutes(5);

	private WebhookInbox _inbox = null!;

	[SetUp]
	public async Task Connect()
	{
		if (!WebhookInbox.IsConfigured || OmiseTestConfig.WebhookChannel == null)
			Assert.Ignore("Set WEBHOOK_INBOX_URL, WEBHOOK_INBOX_TOKEN and OMISE_WEBHOOK_CHANNEL to receive real deliveries.");
		_ = Api;
		_inbox = await WebhookInbox.ConnectToChannelAsync(OmiseTestConfig.WebhookChannel);
	}

	[TearDown]
	public async Task Disconnect()
	{
		if (_inbox != null)
			await _inbox.DisposeAsync();
	}

	[Test]
	public async Task CapturedCharge_SendsCreate()
	{
		var charge = await ChargeCardAsync();

		var created = await WaitForAsync(OmiseEventKeys.ChargeCreate, charge.Id!);

		Assert.That(created.Data!.Object, Is.EqualTo("charge"));
		Assert.That(created.Data!.Status, Is.EqualTo(OmiseChargeStatuses.Successful));
	}

	[Test]
	public async Task AuthorizedCharge_SendsCapture()
	{
		var charge = await ChargeCardAsync(capture: false);
		Ok(await Api.Charges.CaptureAsync(charge.Id!));

		var received = await WaitForAsync(OmiseEventKeys.ChargeCapture, charge.Id!);

		Assert.That(received.Data!.Id, Is.EqualTo(charge.Id));
	}

	[Test]
	public async Task ReversedCharge_SendsReverse()
	{
		var charge = await ChargeCardAsync(capture: false);
		Ok(await Api.Charges.ReverseAsync(charge.Id!));

		var received = await WaitForAsync(OmiseEventKeys.ChargeReverse, charge.Id!);

		Assert.That(received.Data!.Id, Is.EqualTo(charge.Id));
	}

	[Test]
	public async Task UpdatedCharge_SendsUpdate()
	{
		var charge = await ChargeCardAsync();
		Ok(await Api.Charges.UpdateAsync(charge.Id!, new ChargesUpdateRequest { Description = "updated by the tests" }));

		var received = await WaitForAsync(OmiseEventKeys.ChargeUpdate, charge.Id!);

		Assert.That(received.Data!.Id, Is.EqualTo(charge.Id));
	}

	[Test]
	public async Task RefundedCharge_SendsRefundCreate()
	{
		var charge = await ChargeCardAsync();
		var refund = Ok(await Api.Refunds.CreateAsync(charge.Id!, new RefundsCreateRequest { Amount = 10000 }));

		var received = await WaitForAsync(OmiseEventKeys.RefundCreate, refund.Id!);

		Assert.That(received.Data!.Id, Is.EqualTo(refund.Id));
	}

	[Test]
	public async Task Customer_SendsCreateUpdateAndDestroy()
	{
		var customer = Ok(await Api.Customers.CreateAsync(new CustomersCreateRequest { Email = "jane.doe@example.com" }));
		Ok(await Api.Customers.UpdateAsync(customer.Id!, new CustomersUpdateRequest { Description = "updated by the tests" }));
		Ok(await Api.Customers.DeleteAsync(customer.Id!));

		await WaitForAsync(OmiseEventKeys.CustomerCreate, customer.Id!);
		await WaitForAsync(OmiseEventKeys.CustomerUpdate, customer.Id!);
		await WaitForAsync(OmiseEventKeys.CustomerDestroy, customer.Id!);
	}

	[Test]
	public async Task PaidSourceCharge_SendsComplete()
	{
		var charge = await ChargeSourceAsync(SourcesCreateRequestType.Promptpay);
		Ok(await Api.Charges.MarkAsPaidAsync(charge.Id!));

		var received = await WaitForAsync(OmiseEventKeys.ChargeComplete, charge.Id!);

		Assert.That(received.Data!.Status, Is.EqualTo(OmiseChargeStatuses.Successful));
	}

	[Test]
	public async Task ExpiredSourceCharge_SendsExpire()
	{
		var charge = await ChargeSourceAsync(SourcesCreateRequestType.AlipayCn);
		Ok(await Api.Charges.ExpireAsync(charge.Id!));

		var received = await WaitForAsync(OmiseEventKeys.ChargeExpire, charge.Id!);

		Assert.That(received.Data!.Id, Is.EqualTo(charge.Id));
	}

	[Test]
	public async Task Schedule_SendsCreateAndDestroy()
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

		await WaitForAsync(OmiseEventKeys.ScheduleCreate, schedule.Id!);
		await WaitForAsync(OmiseEventKeys.ScheduleDestroy, schedule.Id!);
	}

	[Test]
	public async Task SentTransfer_SendsSendAndPay()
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

		await WaitForAsync(OmiseEventKeys.TransferSend, transfer.Id!);
		await WaitForAsync(OmiseEventKeys.TransferPay, transfer.Id!);
	}

	[Test]
	public async Task CustomerCard_SendsCardEvents()
	{
		var customer = Ok(await Api.Customers.CreateAsync(new CustomersCreateRequest { Card = await CardTokenAsync(), Email = "jane.doe@example.com" }));
		var cardId = customer.Cards!.Data![0].Id!;
		Ok(await Api.Cards.UpdateAsync(customer.Id!, cardId, new CardsUpdateRequest { Name = "Jane Q Doe" }));
		Ok(await Api.Cards.DeleteAsync(customer.Id!, cardId));
		Ok(await Api.Customers.DeleteAsync(customer.Id!));

		await WaitForAsync(OmiseEventKeys.CustomerUpdateCard, customer.Id!);
		await WaitForAsync(OmiseEventKeys.CardUpdate, cardId);
		await WaitForAsync(OmiseEventKeys.CardDestroy, cardId);
	}

	[Test]
	public async Task Dispute_SendsCreateUpdateAndClose()
	{
		var charge = await ChargeCardAsync();
		var dispute = Ok(await Api.Disputes.CreateForChargeAsync(charge.Id!));
		Ok(await Api.Disputes.UpdateAsync(dispute.Id!, new DisputesUpdateRequest { Message = "The goods were delivered." }));
		Ok(await Api.Disputes.CloseAsync(dispute.Id!, new DisputesCloseRequest { Status = DisputesCloseRequestStatus.Won }));

		await WaitForAsync(OmiseEventKeys.DisputeCreate, dispute.Id!);
		await WaitForAsync(OmiseEventKeys.DisputeUpdate, dispute.Id!);
		await WaitForAsync(OmiseEventKeys.DisputeClose, dispute.Id!);
	}

	[Test]
	public async Task RecipientAndTransfer_SendTheirEvents()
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

		await WaitForAsync(OmiseEventKeys.RecipientCreate, recipient.Id!);
		await WaitForAsync(OmiseEventKeys.RecipientUpdate, recipient.Id!);
		await WaitForAsync(OmiseEventKeys.RecipientVerify, recipient.Id!);
		await WaitForAsync(OmiseEventKeys.TransferCreate, transfer.Id!);
		await WaitForAsync(OmiseEventKeys.TransferDestroy, transfer.Id!);
		await WaitForAsync(OmiseEventKeys.RecipientDestroy, recipient.Id!);
	}

	private async Task<OmiseEvent> WaitForAsync(string key, string objectId)
	{
		var delivery = await _inbox.WaitForAsync(candidate => Find(candidate.Text, key, objectId) != null,
			Delivery, $"{key} of {objectId}");

		if (OmiseTestConfig.WebhookSecret != null)
		{
			var verifier = new OmiseWebhookVerifier(OmiseTestConfig.WebhookSecret);
			Assert.That(verifier.Verify(delivery.Text, delivery.Header("Omise-Signature"), delivery.Header("Omise-Signature-Timestamp")),
				Is.True, "The signature of the delivery does not match.");
		}

		return Find(delivery.Text, key, objectId)!;
	}

	private static OmiseEvent? Find(string body, string key, string objectId)
	{
		try
		{
			var evt = OmiseWebhookReader.Parse(body);
			return evt.Key == key && evt.Data?.Id == objectId ? evt : null;
		}
		catch (ArgumentException)
		{
			return null;
		}
	}
}
