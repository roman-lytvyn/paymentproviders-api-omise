using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Omise.Models;

public class AccountUpdateRequest
{
    /// <summary>Whether account chaining is enabled</summary>
    [JsonProperty("chain_enabled")]
    public bool? ChainEnabled { get; set; }

    /// <summary>For account chaining, URI to which submerchant is redirected after they have authorized you (the master merchant) to make API calls on their behalf</summary>
    [JsonProperty("chain_return_uri")]
    public string? ChainReturnUri { get; set; }

    /// <summary>Object specifying the metadata keys to include in data exports using the Dashboard</summary>
    [JsonProperty("metadata_export_keys")]
    public Dictionary<string, dynamic>? MetadataExportKeys { get; set; }

    /// <summary>URI to which account events are pushed. See Webhooks and Events</summary>
    [JsonProperty("webhook_uri")]
    public string? WebhookUri { get; set; }

    /// <summary>Whether merchant absorbs the interest for installment payments by default. Note: can be overridden for a given charge or source by passing the zero_interest_installments parameter on charge or source creation</summary>
    [JsonProperty("zero_interest_installments")]
    public bool? ZeroInterestInstallments { get; set; }
}
