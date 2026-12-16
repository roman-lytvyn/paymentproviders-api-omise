namespace PaymentProviders.Api.Omise.IntegrationTests;

/// <summary>
/// Base of the integration tests, which call the Omise API in test mode with the keys of a test account. They are
/// skipped (not failed) when no secret key is configured, see <see cref="OmiseTestConfig"/>.
/// </summary>
public abstract class TestsBase
{
	/// <summary>A test card number that Omise accepts.</summary>
	protected const string AcceptedCard = "4242424242424242";

	/// <summary>A test card number whose charges fail with <c>insufficient_fund</c>.</summary>
	protected const string DeclinedCard = "4111111111140011";

	private static OmiseApiClient? _client;

	/// <summary>A client whose requests are counted in the endpoint report.</summary>
	protected static OmiseApiClient Api
	{
		get
		{
			if (!OmiseTestConfig.IsComplete)
				Assert.Ignore("Set OMISE_SECRET_KEY (or OMISE_KEY_FILE) to the secret key of an Omise test account to run the integration tests.");

			return _client ??= new OmiseApiClient(new OmiseApiSettings
			{
				SecretKey = OmiseTestConfig.SecretKey!,
				PublicKey = OmiseTestConfig.PublicKey,
				Timeout = TimeSpan.FromSeconds(60)
			}, innerHandler: new EndpointRecorder());
		}
	}

	/// <summary>Fails the test unless Omise accepted the call, and returns what it answered with.</summary>
	protected static T Ok<T>(OmiseResponse<T> response)
	{
		Assert.That(response.IsSuccess, Is.True, Describe(response));
		Assert.That(response.Value, Is.Not.Null);
		return response.Value!;
	}

	/// <summary>Fails the test unless Omise refused the call with an error of the 4xx kind.</summary>
	protected static void Refused(OmiseResponse response)
	{
		Assert.That((int)response.StatusCode, Is.InRange(400, 499), Describe(response));
		Assert.That(response.Error, Is.Not.Null);
	}

	/// <summary>The status and error of a response, for assertion messages.</summary>
	protected static string Describe(OmiseResponse response) =>
		$"{(int)response.StatusCode}: {response.Error}";

	/// <summary>A value that no earlier run has used.</summary>
	protected static string Unique(string prefix) => $"{prefix}-{DateTime.UtcNow:yyMMddHHmmss}-{Guid.NewGuid().ToString("N")[..6]}";

	/// <summary>Turns a test card into a single-use token.</summary>
	protected static async Task<string> CardTokenAsync(string cardNumber = AcceptedCard) =>
		Ok(await Api.Tokens.CreateAsync(new TokensCreateRequest
		{
			Card = new TokensCreateRequestCard
			{
				Name = "Jane Doe",
				Number = cardNumber,
				ExpirationMonth = 12,
				ExpirationYear = DateTime.UtcNow.Year + 2,
				SecurityCode = "123"
			}
		})).Id!;

	/// <summary>
	/// Starts a charge with a payment source that is left pending: <c>promptpay</c> can be marked as paid or failed,
	/// <c>alipay_cn</c> can also be expired.
	/// </summary>
	protected static async Task<Charge> ChargeSourceAsync(string type, long amount = 100000)
	{
		var source = Ok(await Api.Sources.CreateAsync(new SourcesCreateRequest { Amount = amount, Currency = "thb", Type = type }));
		return Ok(await Api.Charges.CreateAsync(new ChargesCreateRequest
		{
			Amount = amount,
			Currency = "thb",
			Source = source.Id,
			ReturnUri = "https://example.com/return",
			RefId = Unique("order")
		}));
	}

	/// <summary>Charges a test card, captured at once unless <paramref name="capture"/> is false.</summary>
	protected static async Task<Charge> ChargeCardAsync(string cardNumber = AcceptedCard, bool capture = true, long amount = 100000)
	{
		var token = await CardTokenAsync(cardNumber);
		return Ok(await Api.Charges.CreateAsync(new ChargesCreateRequest
		{
			Amount = amount,
			Currency = "thb",
			Card = token,
			Capture = capture,
			RefId = Unique("order")
		}));
	}
}
