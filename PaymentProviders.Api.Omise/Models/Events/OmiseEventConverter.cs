using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace PaymentProviders.Api.Omise.Models;

/// <summary>
/// Reads an event. The <c>data</c> is read on its own: data that does not fit its model leaves only
/// <see cref="OmiseEvent.Data"/> empty and never fails the whole event.
/// </summary>
internal sealed class OmiseEventConverter : JsonConverter
{
	public override bool CanWrite => false;

	public override bool CanConvert(Type objectType) => objectType == typeof(OmiseEvent);

	public override object? ReadJson(JsonReader reader, Type objectType, object? existingValue, JsonSerializer serializer)
	{
		if (reader.TokenType == JsonToken.Null)
			return null;

		var json = JObject.Load(reader);
		var data = json["data"] as JObject;
		json.Remove("data");

		var result = new OmiseEvent();
		using (var rest = json.CreateReader())
			serializer.Populate(rest, result);

		if (data != null)
		{
			try
			{
				result.Data = data.ToObject<EventData>(serializer);
			}
			catch (JsonException)
			{
			}
		}

		return result;
	}

	public override void WriteJson(JsonWriter writer, object? value, JsonSerializer serializer) =>
		throw new NotSupportedException();
}
