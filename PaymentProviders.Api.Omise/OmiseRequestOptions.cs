namespace PaymentProviders.Api.Omise;

/// <summary>Headers of a single call.</summary>
public class OmiseRequestOptions
{
	/// <summary><c>Omise-Version</c>: the API version for this call, such as <c>2019-05-29</c>. It takes precedence over the version of the client and of the account.</summary>
	public string? ApiVersion { get; set; }
}
