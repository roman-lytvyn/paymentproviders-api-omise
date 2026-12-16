using System.Net.Http.Headers;
using System.Text;

namespace PaymentProviders.Api.Omise.Auth;

/// <summary>
/// Adds <c>Authorization: Basic</c> with a key as user name and an empty password. The calls to <c>/tokens</c> go to
/// the vault host and use the public key when there is one; all other calls use the secret key. The
/// <c>Omise-Version</c> header of the settings is added when the call does not carry its own.
/// </summary>
internal sealed class OmiseAuthHandler : DelegatingHandler
{
	private readonly OmiseApiSettings _settings;
	private readonly string _secret;
	private readonly string _public;
	private readonly Uri _vault;

	public OmiseAuthHandler(OmiseApiSettings settings, HttpMessageHandler inner) : base(inner)
	{
		_settings = settings;
		_secret = Encode(settings.SecretKey);
		_public = Encode(string.IsNullOrWhiteSpace(settings.PublicKey) ? settings.SecretKey : settings.PublicKey!);
		_vault = new Uri(settings.VaultAddress);
	}

	protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		var uri = request.RequestUri!;
		var token = uri.AbsolutePath == "/tokens" || uri.AbsolutePath.StartsWith("/tokens/", StringComparison.Ordinal);
		if (token)
			request.RequestUri = new UriBuilder(uri) { Scheme = _vault.Scheme, Host = _vault.Host, Port = _vault.Port }.Uri;

		request.Headers.Authorization = new AuthenticationHeaderValue("Basic", token ? _public : _secret);
		if (!string.IsNullOrEmpty(_settings.ApiVersion) && !request.Headers.Contains("Omise-Version"))
			request.Headers.TryAddWithoutValidation("Omise-Version", _settings.ApiVersion);
		if (!request.Headers.UserAgent.Any())
			request.Headers.TryAddWithoutValidation("User-Agent", "PaymentProviders.Api.Omise");

		return base.SendAsync(request, cancellationToken);
	}

	private static string Encode(string key) => Convert.ToBase64String(Encoding.UTF8.GetBytes(key + ":"));
}
