using System.Net;

namespace PaymentProviders.Api.Omise;

/// <summary>The outcome of one Omise call. API errors are returned here, not thrown.</summary>
public partial class OmiseResponse
{
	public HttpStatusCode StatusCode { get; set; }

	/// <summary>The error Omise returned, when the call failed.</summary>
	public OmiseError? Error { get; set; }

	public bool IsSuccess => Error == null && (int)StatusCode >= 200 && (int)StatusCode < 300;
}
