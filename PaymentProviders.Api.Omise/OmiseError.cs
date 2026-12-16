namespace PaymentProviders.Api.Omise;

/// <summary>The error Omise returned (the <c>error</c> object of the API reference).</summary>
public class OmiseError
{
	/// <summary>The error code, such as <c>authentication_failure</c>, <c>invalid_card</c> or <c>not_found</c>.</summary>
	public string? Code { get; set; }

	/// <summary>An explanation of the error.</summary>
	public string? Message { get; set; }

	/// <summary>The documentation address of the error.</summary>
	public string? Location { get; set; }

	/// <summary>The text of the answer when it is not an error object.</summary>
	public string? Text { get; set; }

	public override string ToString() => string.Join(": ", new[] { Code, Message ?? Text }.Where(text => !string.IsNullOrEmpty(text)));
}
