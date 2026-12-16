namespace PaymentProviders.Api.Omise;

/// <summary>Connection settings of an <see cref="OmiseApiClient"/>.</summary>
public class OmiseApiSettings
{
	/// <summary>The secret key (<c>skey_...</c>); it is the user name of HTTP Basic authentication, with an empty password. A test key works in test mode, a live key in live mode.</summary>
	public string SecretKey { get; set; } = null!;

	/// <summary>The public key (<c>pkey_...</c>). Card tokens are created on the vault host with it; when it is not set the secret key is used instead.</summary>
	public string? PublicKey { get; set; }

	/// <summary>The API version sent in the <c>Omise-Version</c> header, for example <c>2019-05-29</c>. When not set, the version of the account applies.</summary>
	public string? ApiVersion { get; set; }

	/// <summary>The address of the API. The default is <c>https://api.omise.co</c>.</summary>
	public string ApiAddress { get; set; } = "https://api.omise.co";

	/// <summary>The address of the vault, which creates and reads card tokens. The default is <c>https://vault.omise.co</c>.</summary>
	public string VaultAddress { get; set; } = "https://vault.omise.co";

	/// <summary>How long to wait for an answer. When not set, the <see cref="System.Net.Http.HttpClient"/> default of 100 seconds applies.</summary>
	public TimeSpan? Timeout { get; set; }
}
