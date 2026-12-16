using System.Security.Cryptography;
using System.Text;
using PaymentProviders.Api.Omise.Webhooks;

namespace PaymentProviders.Api.Omise.UnitTests;

public class WebhookTests
{
	private static readonly byte[] Secret = Encoding.UTF8.GetBytes("webhook-secret-bytes-1");
	private static readonly string SecretText = Convert.ToBase64String(Secret);
	private const string Body = "{\"object\":\"event\",\"key\":\"charge.complete\"}";

	private static string Sign(string timestamp, string body, byte[]? secret = null)
	{
		using var hmac = new HMACSHA256(secret ?? Secret);
		return string.Concat(hmac.ComputeHash(Encoding.UTF8.GetBytes(timestamp + "." + body)).Select(b => b.ToString("x2")));
	}

	[Test]
	public void AcceptsAValidSignature()
	{
		Assert.That(new OmiseWebhookVerifier(SecretText).Verify(Body, Sign("1758696391", Body), "1758696391"), Is.True);
	}

	[Test]
	public void AcceptsEitherSignatureDuringRotation()
	{
		var old = Sign("1758696391", Body, Encoding.UTF8.GetBytes("other-secret"));
		var header = old + "," + Sign("1758696391", Body);

		Assert.That(new OmiseWebhookVerifier(SecretText).Verify(Body, header, "1758696391"), Is.True);
	}

	[Test]
	public void RejectsATamperedBodyAndTimestamp()
	{
		var verifier = new OmiseWebhookVerifier(SecretText);
		var signature = Sign("1758696391", Body);

		Assert.That(verifier.Verify(Body + " ", signature, "1758696391"), Is.False);
		Assert.That(verifier.Verify(Body, signature, "1758696392"), Is.False);
		Assert.That(verifier.Verify(Body, "zz", "1758696391"), Is.False);
		Assert.That(verifier.Verify(Body, null, "1758696391"), Is.False);
	}

	[Test]
	public void RejectsAnOldTimestampWhenAToleranceIsGiven()
	{
		var verifier = new OmiseWebhookVerifier(SecretText);
		var signature = Sign("1758696391", Body);
		var sentAt = DateTimeOffset.FromUnixTimeSeconds(1758696391);

		Assert.That(verifier.Verify(Body, signature, "1758696391", TimeSpan.FromMinutes(5), sentAt.AddMinutes(1)), Is.True);
		Assert.That(verifier.Verify(Body, signature, "1758696391", TimeSpan.FromMinutes(5), sentAt.AddMinutes(10)), Is.False);
	}
}
