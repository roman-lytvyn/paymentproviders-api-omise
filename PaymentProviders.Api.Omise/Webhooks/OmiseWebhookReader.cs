using Newtonsoft.Json;
using PaymentProviders.Api.Omise.Models;

namespace PaymentProviders.Api.Omise.Webhooks;

/// <summary>Reads the body of a webhook. Check the signature with <see cref="OmiseWebhookVerifier"/> first.</summary>
public static class OmiseWebhookReader
{
	/// <summary>Reads the body of a webhook into the event it carries.</summary>
	/// <param name="body">The raw body, exactly as it was received.</param>
	/// <exception cref="ArgumentException">The body is empty or is not an event.</exception>
	public static OmiseEvent Parse(string body)
	{
		if (string.IsNullOrWhiteSpace(body))
			throw new ArgumentException("A webhook body is required.", nameof(body));

		try
		{
			return JsonConvert.DeserializeObject<OmiseEvent>(body) ?? throw new ArgumentException("The body is not an event.", nameof(body));
		}
		catch (JsonException ex)
		{
			throw new ArgumentException("The body is not an event.", nameof(body), ex);
		}
	}
}
