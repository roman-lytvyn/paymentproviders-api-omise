using System.Net;

namespace PaymentProviders.Api.Omise.UnitTests;

public class ResponseModelTests
{
	[Test]
	public async Task Account_ReadsADecimalMaxTransferAmount()
	{
		var stub = new StubHandler(_ => StubHandler.Json(HttpStatusCode.OK,
			"""{"object":"account","id":"acct_1","transfer_config":{"min_transfer_amount":"30.00","max_transfer_amount":"2000000000.00","is_payout_enabled":true}}"""));

		var response = await stub.Client().Account.GetAsync();

		Assert.That(response.IsSuccess, Is.True, response.Error?.ToString());
		Assert.That(response.Value!.TransferConfig!.MaxTransferAmount, Is.EqualTo(2000000000m));
	}

	[Test]
	public async Task Capability_ReadsInstallmentTermsAsAList()
	{
		var stub = new StubHandler(_ => StubHandler.Json(HttpStatusCode.OK,
			"""{"object":"capability","location":"/capability","payment_methods":[{"object":"payment_method","name":"installment_bay","installment_terms":[3,4,6,9,10]}]}"""));

		var response = await stub.Client().Capability.GetAsync();

		Assert.That(response.IsSuccess, Is.True, response.Error?.ToString());
		Assert.That(response.Value!.PaymentMethods![0].InstallmentTerms, Is.EqualTo(new long[] { 3, 4, 6, 9, 10 }));
	}
}
