namespace PaymentProviders.Api.Omise.IntegrationTests;

public class WebhookLimitsTests
{
	[Test]
	public void EveryEventKeyOfTheLibraryIsRaisedOrHasAReason()
	{
		var covered = WebhookLimits.Raised.Concat(WebhookLimits.Reasons.Keys);
		Assert.That(WebhookLimits.LibraryKeys().Where(key => !covered.Contains(key)), Is.Empty);
	}

	[Test]
	public void NoEventKeyIsBothCoveredAndLimited()
	{
		Assert.That(WebhookLimits.Raised.Concat(WebhookLimits.Delivered).Where(WebhookLimits.Reasons.ContainsKey), Is.Empty);
	}

	[Test]
	public void EveryDeliveredKeyIsAlsoRaised()
	{
		Assert.That(WebhookLimits.Delivered.Where(key => !WebhookLimits.Raised.Contains(key)), Is.Empty);
	}
}
