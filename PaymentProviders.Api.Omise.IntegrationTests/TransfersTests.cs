using PaymentProviders.Api.Omise.Models;

namespace PaymentProviders.Api.Omise.IntegrationTests;

public class TransfersTests : TestsBase
{
	[Test]
	public async Task Transfer_IsCreatedReadListedAndDeleted()
	{
		var recipient = await CreateRecipientAsync();
		try
		{
			var verified = Ok(await Api.Recipients.VerifyAsync(recipient.Id!));
			Assert.That(verified.Verified, Is.True);

			var transfer = Ok(await Api.Transfers.CreateAsync(new TransfersCreateRequest { Amount = 100000, Recipient = recipient.Id }));
			Assert.That(transfer.Recipient, Is.EqualTo(recipient.Id));
			Assert.That(transfer.Amount, Is.EqualTo(100000));

			Assert.That(Ok(await Api.Transfers.GetAsync(transfer.Id!)).Id, Is.EqualTo(transfer.Id));
			Assert.That(Ok(await Api.Transfers.ListAsync()).Data!.Select(t => t.Id), Contains.Item(transfer.Id));

			Ok(await Api.Transfers.CallbackAsync(transfer.Id!, new TransfersCallbackRequest()));

			var deleted = Ok(await Api.Transfers.DeleteAsync(transfer.Id!));
			Assert.That(deleted.Id, Is.EqualTo(transfer.Id));
			Refused(await Api.Transfers.GetAsync(transfer.Id!));
		}
		finally
		{
			await Api.Recipients.DeleteAsync(recipient.Id!);
		}
	}

	[Test]
	public async Task Transfer_ToAVerifiedRecipient_IsSentAndPaid()
	{
		var recipient = await CreateRecipientAsync();
		try
		{
			Ok(await Api.Recipients.VerifyAsync(recipient.Id!));
			var transfer = Ok(await Api.Transfers.CreateAsync(new TransfersCreateRequest { Amount = 100000, Recipient = recipient.Id }));

			var sent = Ok(await Api.Transfers.MarkAsSentAsync(transfer.Id!));
			Assert.That(sent.Sent, Is.True);
			Assert.That(sent.Paid, Is.False);

			var paid = Ok(await Api.Transfers.MarkAsPaidAsync(transfer.Id!));
			Assert.That(paid.Paid, Is.True);
			Assert.That(paid.Transactions, Is.Not.Empty);
		}
		finally
		{
			await Api.Recipients.DeleteAsync(recipient.Id!);
		}
	}

	[Test]
	public async Task Transfer_ToAnUnverifiedRecipient_CannotBeSent()
	{
		var recipient = await CreateRecipientAsync();
		try
		{
			var transfer = Ok(await Api.Transfers.CreateAsync(new TransfersCreateRequest { Amount = 100000, Recipient = recipient.Id }));
			try
			{
				Refused(await Api.Transfers.MarkAsSentAsync(transfer.Id!));
				Refused(await Api.Transfers.MarkAsPaidAsync(transfer.Id!));
			}
			finally
			{
				await Api.Transfers.DeleteAsync(transfer.Id!);
			}
		}
		finally
		{
			await Api.Recipients.DeleteAsync(recipient.Id!);
		}
	}

	[Test]
	public async Task Transfer_ToAnUnknownRecipient_IsRefused()
	{
		var response = await Api.Transfers.CreateAsync(new TransfersCreateRequest { Amount = 100000, Recipient = "recp_test_unknown" });

		Refused(response);
	}

	[Test]
	public async Task TransferSchedules_AreListed()
	{
		Ok(await Api.TransferSchedules.ListAsync());
	}

	[Test]
	public async Task Receipts_AreListed()
	{
		Ok(await Api.Receipts.ListAsync());
	}

	[Test]
	public async Task UnknownReceipt_IsRefused()
	{
		Refused(await Api.Receipts.GetAsync("rcpt_test_unknown"));
	}

	[Test]
	public async Task UnknownOccurrence_IsRefused()
	{
		Refused(await Api.Occurrences.GetAsync("occu_test_unknown"));
	}

	[Test]
	public async Task OccurrencesOfAnUnknownSchedule_AreRefused()
	{
		Refused(await Api.Occurrences.ListForScheduleAsync("schd_test_unknown"));
	}

	private static async Task<Recipient> CreateRecipientAsync() =>
		Ok(await Api.Recipients.CreateAsync(new RecipientsCreateRequest
		{
			Name = "Jane Doe",
			Email = "jane.doe@example.com",
			Type = RecipientsCreateRequestType.Individual,
			BankAccount = new RecipientsCreateRequestBankAccount { Brand = "bbl", Number = "1234567890", Name = "Jane Doe" }
		}));
}
