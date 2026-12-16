namespace PaymentProviders.Api.Omise.IntegrationTests;

public class SandboxLimitsTests
{
	[Test]
	public void EveryLimitNamesAnEndpointOfTheClient() =>
		Assert.That(SandboxLimits.Reasons.Keys.Where(endpoint => !EndpointReport.AllEndpoints().Contains(endpoint)), Is.Empty);
}
