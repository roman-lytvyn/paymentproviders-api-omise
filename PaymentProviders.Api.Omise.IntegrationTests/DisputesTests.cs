using PaymentProviders.Api.Omise.Models;

namespace PaymentProviders.Api.Omise.IntegrationTests;

/// <summary>Test mode lets a charge be disputed on demand, which opens a dispute that can be answered and closed.</summary>
public class DisputesTests : TestsBase
{
	private const string Open = "open";
	private const string Pending = "pending";
	private const string Won = "won";
	private const string Lost = "lost";

	[Test]
	public async Task Dispute_IsRepliedToAndClosedAsWon()
	{
		var charge = await ChargeCardAsync();
		var dispute = Ok(await Api.Disputes.CreateForChargeAsync(charge.Id!));
		Assert.That(dispute.Status, Is.EqualTo(Open));
		Assert.That(dispute.Charge, Is.EqualTo(charge.Id));
		try
		{
			Assert.That(Ok(await Api.Disputes.GetAsync(dispute.Id!)).Id, Is.EqualTo(dispute.Id));
			Assert.That(Ok(await Api.Disputes.ListOpenAsync(new DisputesListOpenOptions { Order = DisputesListOrder.ReverseChronological })).Data!.Select(d => d.Id), Contains.Item(dispute.Id));
			Assert.That(Ok(await Api.Disputes.ListAsync()).Data, Is.Not.Empty);

			Assert.That(Ok(await Api.Documents.ListAsync(dispute.Id!)).Data, Is.Empty);

			using var file = new MemoryStream(Convert.FromBase64String("iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR4nGNgAAIAAAUAAXpeqz8AAAAASUVORK5CYII="));
			var document = Ok(await Api.Documents.CreateAsync(dispute.Id!, file, "evidence.png", "image/png"));
			Assert.That(document.Filename, Is.EqualTo("evidence.png"));
			Assert.That(Ok(await Api.Documents.GetAsync(dispute.Id!, document.Id!)).Id, Is.EqualTo(document.Id));
			Assert.That(Ok(await Api.Documents.ListAsync(dispute.Id!)).Data!.Select(d => d.Id), Contains.Item(document.Id));
			Assert.That(Ok(await Api.Documents.DeleteAsync(dispute.Id!, document.Id!)).Deleted, Is.True);

			var updated = Ok(await Api.Disputes.UpdateAsync(dispute.Id!, new DisputesUpdateRequest { Message = "The goods were delivered." }));
			Assert.That(updated.Message, Is.EqualTo("The goods were delivered."));
			Assert.That(updated.Status, Is.EqualTo(Pending));
			Assert.That(Ok(await Api.Disputes.ListPendingAsync(new DisputesListPendingOptions { Order = DisputesListOrder.ReverseChronological })).Data!.Select(d => d.Id), Contains.Item(dispute.Id));
		}
		finally
		{
			var closed = Ok(await Api.Disputes.CloseAsync(dispute.Id!, new DisputesCloseRequest { Status = DisputesCloseRequestStatus.Won }));
			Assert.That(closed.Status, Is.EqualTo(Won));
		}

		Assert.That(Ok(await Api.Disputes.ListClosedAsync(new DisputesListClosedOptions { Order = DisputesListOrder.ReverseChronological })).Data!.Select(d => d.Id), Contains.Item(dispute.Id));
	}

	[Test]
	public async Task Dispute_IsAcceptedAndLost()
	{
		var charge = await ChargeCardAsync();
		var dispute = Ok(await Api.Disputes.CreateForChargeAsync(charge.Id!));

		var accepted = Ok(await Api.Disputes.AcceptAsync(dispute.Id!));

		Assert.That(accepted.Status, Is.EqualTo(Lost));
	}

	[Test]
	public async Task Dispute_ClosedAsLost()
	{
		var charge = await ChargeCardAsync();
		var dispute = Ok(await Api.Disputes.CreateForChargeAsync(charge.Id!));

		var closed = Ok(await Api.Disputes.CloseAsync(dispute.Id!, new DisputesCloseRequest { Status = DisputesCloseRequestStatus.Lost }));

		Assert.That(closed.Status, Is.EqualTo(Lost));
	}

	[Test]
	public async Task ClosedDispute_CannotBeAccepted()
	{
		var charge = await ChargeCardAsync();
		var dispute = Ok(await Api.Disputes.CreateForChargeAsync(charge.Id!));
		Ok(await Api.Disputes.CloseAsync(dispute.Id!, new DisputesCloseRequest { Status = DisputesCloseRequestStatus.Won }));

		Refused(await Api.Disputes.AcceptAsync(dispute.Id!));
	}

	[Test]
	public async Task UnknownDispute_IsRefused()
	{
		Refused(await Api.Disputes.GetAsync("dspt_test_unknown"));
	}
}
