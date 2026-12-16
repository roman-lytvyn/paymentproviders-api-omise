using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace PaymentProviders.Api.Omise.Webhooks;

/// <summary>
/// Checks that a webhook comes from Omise. Omise signs <c>{Omise-Signature-Timestamp}.{raw body}</c> with
/// HMAC-SHA256, using the Base64-decoded webhook secret, and sends the hex digest in <c>Omise-Signature</c>. While a
/// secret is being rotated the header carries two comma-separated signatures; a match with either one is accepted.
/// </summary>
public class OmiseWebhookVerifier
{
	private readonly byte[] _secret;

	/// <param name="webhookSecret">The webhook secret of the dashboard, as shown there (Base64).</param>
	public OmiseWebhookVerifier(string webhookSecret)
	{
		if (string.IsNullOrWhiteSpace(webhookSecret))
			throw new ArgumentException("A webhook secret is required.", nameof(webhookSecret));

		_secret = Convert.FromBase64String(webhookSecret);
	}

	/// <summary>Checks the signature of a webhook.</summary>
	/// <param name="body">The raw body, exactly as it was received.</param>
	/// <param name="signature">The <c>Omise-Signature</c> header.</param>
	/// <param name="timestamp">The <c>Omise-Signature-Timestamp</c> header.</param>
	public bool Verify(string? body, string? signature, string? timestamp)
	{
		if (body == null || string.IsNullOrWhiteSpace(signature) || string.IsNullOrWhiteSpace(timestamp))
			return false;

		byte[] expected;
		using (var hmac = new HMACSHA256(_secret))
			expected = hmac.ComputeHash(Encoding.UTF8.GetBytes(timestamp + "." + body));

		var matched = false;
		foreach (var candidate in signature!.Split(','))
		{
			var bytes = FromHex(candidate.Trim());
			if (bytes != null && FixedTimeEquals(bytes, expected))
				matched = true;
		}

		return matched;
	}

	/// <summary>Checks the signature and that the timestamp is no older (and no newer) than <paramref name="tolerance"/>, which protects against replayed requests.</summary>
	public bool Verify(string? body, string? signature, string? timestamp, TimeSpan tolerance, DateTimeOffset? now = null)
	{
		if (!Verify(body, signature, timestamp))
			return false;
		if (!long.TryParse(timestamp, NumberStyles.None, CultureInfo.InvariantCulture, out var seconds))
			return false;

		var age = (now ?? DateTimeOffset.UtcNow) - DateTimeOffset.FromUnixTimeSeconds(seconds);
		return age.Duration() <= tolerance;
	}

	private static byte[]? FromHex(string text)
	{
		if (text.Length == 0 || text.Length % 2 != 0)
			return null;

		var bytes = new byte[text.Length / 2];
		for (var i = 0; i < bytes.Length; i++)
		{
			if (!byte.TryParse(text.Substring(i * 2, 2), NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out bytes[i]))
				return null;
		}

		return bytes;
	}

	private static bool FixedTimeEquals(byte[] left, byte[] right)
	{
		if (left.Length != right.Length)
			return false;

		var difference = 0;
		for (var i = 0; i < left.Length; i++)
			difference |= left[i] ^ right[i];
		return difference == 0;
	}
}
