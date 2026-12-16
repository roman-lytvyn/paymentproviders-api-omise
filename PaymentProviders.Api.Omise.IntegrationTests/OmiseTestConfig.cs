using System.Text.Json;

namespace PaymentProviders.Api.Omise.IntegrationTests;

/// <summary>
/// Settings of the Omise test-mode account the integration tests run against. Each value comes from an environment
/// variable, with a JSON key file as the fallback. The file is named by <c>OMISE_KEY_FILE</c> and holds the members
/// named in brackets:
/// <list type="bullet">
/// <item><c>OMISE_SECRET_KEY</c> [<c>secretKey</c>] - the test secret key (<c>skey_test_...</c>).</item>
/// <item><c>OMISE_PUBLIC_KEY</c> [<c>publicKey</c>] - the test public key (<c>pkey_test_...</c>); when it is missing the secret key creates the tokens.</item>
/// <item><c>OMISE_WEBHOOK_SECRET</c> [<c>webhookSecret</c>] - optional: the webhook secret of the account, to check the
/// signature of real deliveries.</item>
/// <item><c>OMISE_WEBHOOK_CHANNEL</c> [<c>webhookChannel</c>] - optional: the channel of the webhook inbox that the
/// webhook endpoint of the account points to, see <see cref="WebhookInbox"/>.</item>
/// </list>
/// </summary>
public static class OmiseTestConfig
{
	public static string? SecretKey => Read("OMISE_SECRET_KEY", "secretKey");

	public static string? PublicKey => Read("OMISE_PUBLIC_KEY", "publicKey");

	public static string? WebhookSecret => Read("OMISE_WEBHOOK_SECRET", "webhookSecret");

	public static string? WebhookChannel => Read("OMISE_WEBHOOK_CHANNEL", "webhookChannel");

	public static bool IsComplete => SecretKey != null;

	private static string? Read(string variable, string member)
	{
		var value = Environment.GetEnvironmentVariable(variable);
		if (string.IsNullOrWhiteSpace(value))
			value = FromFile(member);
		return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
	}

	private static string? FromFile(string member)
	{
		var path = Environment.GetEnvironmentVariable("OMISE_KEY_FILE");
		if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
			return null;

		var text = File.ReadAllText(path);
		if (string.IsNullOrWhiteSpace(text))
			return null;

		using var document = JsonDocument.Parse(text);
		if (document.RootElement.ValueKind != JsonValueKind.Object)
			return null;
		foreach (var property in document.RootElement.EnumerateObject())
			if (string.Equals(property.Name, member, StringComparison.OrdinalIgnoreCase) && property.Value.ValueKind == JsonValueKind.String)
				return property.Value.GetString();
		return null;
	}
}
