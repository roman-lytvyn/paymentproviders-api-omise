namespace PaymentProviders.Api.Omise.Webhooks;

/// <summary>The values of the <c>status</c> of a charge.</summary>
public static class OmiseChargeStatuses
{
	/// <summary>The charge was declined or could not be processed; <c>failure_code</c> tells why.</summary>
	public const string Failed = "failed";

	/// <summary>The charge was not completed in time.</summary>
	public const string Expired = "expired";

	/// <summary>The charge waits for the customer or for a capture.</summary>
	public const string Pending = "pending";

	/// <summary>An authorized charge was released before it was captured.</summary>
	public const string Reversed = "reversed";

	/// <summary>The charge is paid.</summary>
	public const string Successful = "successful";
}
