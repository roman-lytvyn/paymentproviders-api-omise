namespace PaymentProviders.Api.Omise;

/// <summary>The outcome of a Omise call that answers with a body.</summary>
public class OmiseResponse<T> : OmiseResponse
{
	/// <summary>The parsed body of a successful call; empty when Omise answered without one.</summary>
	public T? Value { get; set; }
}
