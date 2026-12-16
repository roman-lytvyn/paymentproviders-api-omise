using PaymentProviders.Api.Omise.Webhooks;

namespace PaymentProviders.Api.Omise.UnitTests;

public class WebhookReaderTests
{
	[Test]
	public void ReadsAChargeEvent()
	{
		var body = "{\"object\":\"event\",\"id\":\"evnt_test_1\",\"livemode\":false,\"key\":\"charge.complete\",\"created_at\":\"2026-01-01T00:00:00Z\",\"data\":{\"object\":\"charge\",\"id\":\"chrg_test_1\",\"amount\":100000,\"status\":\"successful\",\"unknown\":1}}";

		var evt = OmiseWebhookReader.Parse(body);

		Assert.That(evt.Key, Is.EqualTo(OmiseEventKeys.ChargeComplete));
		Assert.That(evt.Id, Is.EqualTo("evnt_test_1"));
		Assert.That(evt.Data!.Id, Is.EqualTo("chrg_test_1"));
		Assert.That(evt.Data.Amount, Is.EqualTo(100000));
	}

	[Test]
	public void ReadsAChargeEventMadeWithASource()
	{
		var body = "{\"object\":\"event\",\"key\":\"charge.complete\",\"data\":{\"object\":\"charge\",\"id\":\"chrg_test_1\",\"status\":\"successful\",\"source\":{\"object\":\"source\",\"id\":\"src_test_1\",\"type\":\"promptpay\"}}}";

		var evt = OmiseWebhookReader.Parse(body);

		Assert.That(evt.Data!.Id, Is.EqualTo("chrg_test_1"));
		Assert.That(evt.Data.Source!.Type, Is.EqualTo("promptpay"));
	}

	[Test]
	public void DataThatDoesNotFitLeavesOnlyTheDataEmpty()
	{
		var evt = OmiseWebhookReader.Parse("{\"object\":\"event\",\"key\":\"charge.create\",\"data\":{\"amount\":\"not a number\"}}");

		Assert.That(evt.Key, Is.EqualTo(OmiseEventKeys.ChargeCreate));
		Assert.That(evt.Data, Is.Null);
	}

	[Test]
	public void AnEventWithoutDataIsRead()
	{
		var evt = OmiseWebhookReader.Parse("{\"object\":\"event\",\"key\":\"refund.create\"}");

		Assert.That(evt.Key, Is.EqualTo(OmiseEventKeys.RefundCreate));
		Assert.That(evt.Data, Is.Null);
	}

	[TestCase("")]
	[TestCase("   ")]
	[TestCase("not json")]
	[TestCase("null")]
	public void RejectsABodyThatIsNotAnEvent(string body)
	{
		Assert.Throws<ArgumentException>(() => OmiseWebhookReader.Parse(body));
	}

	[Test]
	public void StatusConstantsMatchTheApi()
	{
		Assert.That(new[] { OmiseChargeStatuses.Failed, OmiseChargeStatuses.Expired, OmiseChargeStatuses.Pending, OmiseChargeStatuses.Reversed, OmiseChargeStatuses.Successful },
			Is.EqualTo(new[] { "failed", "expired", "pending", "reversed", "successful" }));
	}

	[Test]
	public void CardEventKeysMatchTheApi()
	{
		Assert.That(OmiseEventKeys.CustomerUpdateCard, Is.EqualTo("customer.update.card"));
		Assert.That(OmiseWebhookReader.Parse("{\"object\":\"event\",\"key\":\"customer.update.card\"}").Key, Is.EqualTo(OmiseEventKeys.CustomerUpdateCard));
	}
}
