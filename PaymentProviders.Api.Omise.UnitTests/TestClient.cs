namespace PaymentProviders.Api.Omise.UnitTests;

public static class TestClient
{
	public static OmiseApiClient Client(this StubHandler stub) =>
		new(new OmiseApiSettings { SecretKey = "skey_test_1", PublicKey = "pkey_test_1" }, innerHandler: stub);

	public static string Header(this HttpRequestMessage request, string name) =>
		request.Headers.TryGetValues(name, out var values) ? string.Join(",", values) : "";

	public static void AssertSignedIn(HttpRequestMessage request)
	{
		var expected = request.RequestUri!.AbsolutePath.StartsWith("/tokens", StringComparison.Ordinal) ? "pkey_test_1:" : "skey_test_1:";
		Assert.That(request.Headers.Authorization!.Scheme, Is.EqualTo("Basic"));
		Assert.That(request.Headers.Authorization!.Parameter,
			Is.EqualTo(Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(expected))));
	}
}
