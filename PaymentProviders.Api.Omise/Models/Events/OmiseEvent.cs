using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Omise.Models;

/// <summary>An event of the account. A webhook body is an event too; read it with <see cref="Webhooks.OmiseWebhookReader.Parse"/>.</summary>
[JsonConverter(typeof(OmiseEventConverter))]
public class OmiseEvent
{
    /// <summary>Always <c>event</c>.</summary>
    [JsonProperty("object")]
    public string? Object { get; set; }

    /// <summary>The event identifier matching /evnt(_test)?_[0-9a-z]+/.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Whether this is a live (true) or test (false) event.</summary>
    [JsonProperty("livemode")]
    public bool? Livemode { get; set; }

    /// <summary>API path to retrieve the current event object.</summary>
    [JsonProperty("location")]
    public string? Location { get; set; }

    /// <summary>TBD</summary>
    [JsonProperty("actor_uid")]
    public string? ActorUid { get; set; }

    /// <summary>UTC datetime of event creation in ISO 8601 format (YYYY-MM-DDThh:mm:ssZ).</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>Object associated with the triggered event.</summary>
    [JsonProperty("data")]
    public EventData? Data { get; set; }

    /// <summary>The kind of the event, one of <see cref="Webhooks.OmiseEventKeys"/> (for example <c>charge.create</c>).</summary>
    [JsonProperty("key")]
    public string? Key { get; set; }

    /// <summary>The ID of the sub-merchant who triggered the event. Note: This field is applicable only for merchants using Payfac</summary>
    [JsonProperty("team_uid")]
    public string? TeamUid { get; set; }

    /// <summary>TBD</summary>
    [JsonProperty("user_uid")]
    public string? UserUid { get; set; }

    /// <summary>Webhook deliveries for event.</summary>
    [JsonProperty("webhook_deliveries")]
    public List<EventWebhookDeliveriesItem>? WebhookDeliveries { get; set; }
}
