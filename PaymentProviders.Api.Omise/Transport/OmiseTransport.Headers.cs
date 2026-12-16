using System.Net;
using System.Net.Http.Headers;
using Newtonsoft.Json.Linq;

namespace PaymentProviders.Api.Omise.Transport;

internal sealed partial class OmiseTransport
{
	public IDictionary<string, string> Headers(OmiseRequestOptions? requestOptions)
	{
		var headers = new Dictionary<string, string>();
		if (!string.IsNullOrEmpty(requestOptions?.ApiVersion))
			headers["Omise-Version"] = requestOptions!.ApiVersion!;
		return headers;
	}

	static partial void Annotate(OmiseResponse response, HttpResponseHeaders headers)
	{
	}

	// { "object": "error", "location": "...", "code": "...", "message": "..." }
	private static OmiseError ParseError(string? body, HttpStatusCode status)
	{
		if (ReadObject(body) is JObject json)
		{
			var error = new OmiseError { Code = Value(json, "code"), Message = Value(json, "message"), Location = Value(json, "location") };
			if (error.Code != null || error.Message != null)
				return error;
		}

		return Unreadable(string.IsNullOrWhiteSpace(body) ? status.ToString() : body!);
	}

	private static string? Value(JToken? json, string name) =>
		json?[name] is { Type: JTokenType.String or JTokenType.Integer } token ? token.ToString() : null;

	private static OmiseError Unreadable(string message) => new() { Text = message };
}
