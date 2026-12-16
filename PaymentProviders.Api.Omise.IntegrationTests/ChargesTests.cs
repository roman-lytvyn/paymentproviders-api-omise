using PaymentProviders.Api.Omise.Webhooks;

namespace PaymentProviders.Api.Omise.IntegrationTests;

public class ChargesTests : TestsBase
{
	[Test]
	public async Task CardCharge_IsCapturedAndRead()
	{
		var charge = await ChargeCardAsync();

		Assert.That(charge.Status, Is.EqualTo(OmiseChargeStatuses.Successful));
		Assert.That(charge.Paid, Is.True);

		var read = Ok(await Api.Charges.GetAsync(charge.Id!));
		Assert.That(read.Id, Is.EqualTo(charge.Id));
	}

	[Test]
	public async Task DeclinedCard_FailsTheCharge()
	{
		var charge = await ChargeCardAsync(DeclinedCard);

		Assert.That(charge.Status, Is.EqualTo(OmiseChargeStatuses.Failed));
		Assert.That(charge.FailureCode, Is.EqualTo("insufficient_fund"));
	}

	[Test]
	public async Task Charge_WithoutAnAmount_IsRefused()
	{
		Refused(await Api.Charges.CreateAsync(new ChargesCreateRequest { Currency = "thb", Card = await CardTokenAsync() }));
	}

	[Test]
	public async Task AuthorizedCharge_IsCaptured()
	{
		var charge = await ChargeCardAsync(capture: false);
		Assert.That(charge.Status, Is.EqualTo(OmiseChargeStatuses.Pending));
		Assert.That(charge.Authorized, Is.True);

		var captured = Ok(await Api.Charges.CaptureAsync(charge.Id!));

		Assert.That(captured.Status, Is.EqualTo(OmiseChargeStatuses.Successful));
	}

	[Test]
	public async Task AuthorizedCharge_IsReversed()
	{
		var charge = await ChargeCardAsync(capture: false);

		var reversed = Ok(await Api.Charges.ReverseAsync(charge.Id!));

		Assert.That(reversed.Status, Is.EqualTo(OmiseChargeStatuses.Reversed));
	}

	[Test]
	public async Task Charge_IsUpdatedAndListed()
	{
		var charge = await ChargeCardAsync();

		var updated = Ok(await Api.Charges.UpdateAsync(charge.Id!, new ChargesUpdateRequest { Description = "updated by the tests" }));
		Assert.That(updated.Description, Is.EqualTo("updated by the tests"));

		var list = Ok(await Api.Charges.ListAsync(new ChargesListOptions { Limit = 5 }));
		Assert.That(list.Data, Is.Not.Empty);
	}

	[Test]
	public async Task Charge_IsRefundedPartiallyAndTheRefundIsRead()
	{
		var charge = await ChargeCardAsync();

		var refund = Ok(await Api.Refunds.CreateAsync(charge.Id!, new RefundsCreateRequest { Amount = 40000 }));
		Assert.That(refund.Amount, Is.EqualTo(40000));

		Assert.That(Ok(await Api.Refunds.GetAsync(charge.Id!, refund.Id!)).Id, Is.EqualTo(refund.Id));
		Assert.That(Ok(await Api.Refunds.ListForChargeAsync(charge.Id!)).Data, Is.Not.Empty);
		Assert.That(Ok(await Api.Refunds.ListAsync()).Data, Is.Not.Empty);
		Assert.That(Ok(await Api.Charges.GetAsync(charge.Id!)).RefundedAmount, Is.EqualTo(40000));
	}

	[Test]
	public async Task Refund_AboveTheCharge_IsRefused()
	{
		var charge = await ChargeCardAsync();

		Refused(await Api.Refunds.CreateAsync(charge.Id!, new RefundsCreateRequest { Amount = 999999999 }));
	}

	[TestCase("4111111111140011", "insufficient_fund")]
	[TestCase("4111111111130012", "stolen_or_lost_card")]
	[TestCase("4111111111120013", "failed_processing")]
	[TestCase("4111111111110014", "payment_rejected")]
	[TestCase("4111111111190016", "failed_fraud_check")]
	[TestCase("4111111111180017", "invalid_account_number")]
	public async Task FailureCards_FailWithTheirCode(string number, string code)
	{
		var charge = await ChargeCardAsync(number);

		Assert.That(charge.Status, Is.EqualTo(OmiseChargeStatuses.Failed));
		Assert.That(charge.FailureCode, Is.EqualTo(code));
	}

	[Test]
	public async Task CapturedCharge_CannotBeExpiredOrMarked()
	{
		var charge = await ChargeCardAsync();

		Refused(await Api.Charges.ExpireAsync(charge.Id!));
		Refused(await Api.Charges.MarkAsPaidAsync(charge.Id!));
		Refused(await Api.Charges.MarkAsFailedAsync(charge.Id!));
	}

	[Test]
	public async Task PendingSourceCharge_IsMarkedAsPaid()
	{
		var charge = await ChargeSourceAsync(SourcesCreateRequestType.Promptpay);
		Assert.That(charge.Status, Is.EqualTo(OmiseChargeStatuses.Pending));

		var paid = Ok(await Api.Charges.MarkAsPaidAsync(charge.Id!));

		Assert.That(paid.Status, Is.EqualTo(OmiseChargeStatuses.Successful));
		Assert.That(paid.Paid, Is.True);
	}

	[Test]
	public async Task PendingSourceCharge_IsMarkedAsFailed()
	{
		var charge = await ChargeSourceAsync(SourcesCreateRequestType.Promptpay);

		var failed = Ok(await Api.Charges.MarkAsFailedAsync(charge.Id!));

		Assert.That(failed.Status, Is.EqualTo(OmiseChargeStatuses.Failed));
	}

	[Test]
	public async Task PendingSourceCharge_Expires()
	{
		var charge = await ChargeSourceAsync(SourcesCreateRequestType.AlipayCn);

		var expired = Ok(await Api.Charges.ExpireAsync(charge.Id!));

		Assert.That(expired.Status, Is.EqualTo(OmiseChargeStatuses.Expired));
	}

	[Test]
	public async Task PaymentLinks_AreSunset()
	{
		var response = await Api.Links.CreateAsync(new LinksCreateRequest { Amount = 100000, Currency = "thb", Title = Unique("link") });

		Assert.That((int)response.StatusCode, Is.EqualTo(404));
		Assert.That(response.Error!.Code, Is.EqualTo("feature_sunset"));
	}
}
