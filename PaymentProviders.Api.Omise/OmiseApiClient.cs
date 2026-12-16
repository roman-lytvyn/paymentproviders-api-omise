using System.Net.Http.Headers;
using PaymentProviders.Api.Core;
using PaymentProviders.Api.Omise.Auth;
using PaymentProviders.Api.Omise.Transport;

namespace PaymentProviders.Api.Omise;

/// <summary>
/// Entry point of the Omise API. Each area is a property with its operations; every call
/// returns an <see cref="OmiseResponse{T}"/> and never throws for API errors. Create it once and share it.
/// </summary>
public sealed partial class OmiseApiClient
{
	/// <summary>Creates the client.</summary>
	/// <param name="settings">Keys and client options.</param>
	/// <param name="logger">Receives every request and response, including the credentials.</param>
	/// <param name="innerHandler">Handler that performs the requests; a new <see cref="HttpClientHandler"/> when omitted.</param>
	public OmiseApiClient(OmiseApiSettings settings, IApiLogger? logger = null, HttpMessageHandler? innerHandler = null)
	{
		if (settings == null)
			throw new ArgumentNullException(nameof(settings));
		if (string.IsNullOrWhiteSpace(settings.SecretKey))
			throw new ArgumentException("SecretKey is required.", nameof(settings));

		HttpMessageHandler transportHandler = new OmiseAuthHandler(settings, innerHandler ?? new HttpClientHandler());
		var handler = logger != null ? new HttpLoggingHandler(logger, transportHandler) : transportHandler;
		var httpClient = new HttpClient(handler) { BaseAddress = new Uri(settings.ApiAddress) };
		httpClient.DefaultRequestHeaders.UserAgent.Add(new System.Net.Http.Headers.ProductInfoHeaderValue("PaymentProviders.Api.Omise", typeof(OmiseApiClient).Assembly.GetName().Version?.ToString(3)));
		httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
		if (settings.Timeout != null)
			httpClient.Timeout = settings.Timeout.Value;

		CreateServices(new OmiseTransport(settings, _ => httpClient));
	}

	/// <summary>Creates a client for the default API address.</summary>
	/// <param name="secretKey">The secret key; a <c>skey_test_</c> key works in test mode.</param>
	/// <param name="publicKey">The public key, used for card tokens.</param>
	public static OmiseApiClient Create(string secretKey, string? publicKey = null) =>
		new(new OmiseApiSettings { SecretKey = secretKey, PublicKey = publicKey });
}
