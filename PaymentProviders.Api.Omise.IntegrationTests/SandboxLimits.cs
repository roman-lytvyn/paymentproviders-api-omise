namespace PaymentProviders.Api.Omise.IntegrationTests;

/// <summary>Endpoints no test can call successfully with the account as it is set up, each with the reason.</summary>
public static class SandboxLimits
{
	public static IReadOnlyDictionary<string, string> Reasons { get; } = Build();

	private static Dictionary<string, string> Build()
	{
		var reasons = new Dictionary<string, string>();

		Add(reasons, "Omise answers 404 feature_sunset: the Payment Links API has been replaced by Payment Links+, which the client does not cover.",
			"GET /links",
			"POST /links",
			"GET /links/{id}",
			"GET /links/{id}/charges");

		Add(reasons, "An occurrence exists only once a date of a schedule has passed; the schedule of a test starts in the future, so no occurrence ID can be read.",
			"GET /occurrences/{id}");

		Add(reasons, "A receipt exists only after the account has been billed for a period; the list is empty and any receipt ID answers 404.",
			"GET /receipts/{id}");

		return reasons;
	}

	private static void Add(Dictionary<string, string> reasons, string reason, params string[] endpoints)
	{
		foreach (var endpoint in endpoints)
			reasons[endpoint] = reason;
	}
}
