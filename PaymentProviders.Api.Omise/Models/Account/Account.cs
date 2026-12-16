using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Omise.Models;

public class Account
{
    /// <summary>The string account</summary>
    [JsonProperty("object")]
    public string? Object { get; set; }

    /// <summary>The account identifier matching /account(_test)?_[0-9a-z]+/</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Whether this is a live (true) or test (false) account</summary>
    [JsonProperty("livemode")]
    public bool? Livemode { get; set; }

    /// <summary>API path to retrieve the current account object</summary>
    [JsonProperty("location")]
    public string? Location { get; set; }

    /// <summary>Default API version for account. Note: can be overridden for a given request using the header</summary>
    [JsonProperty("api_version")]
    public string? ApiVersion { get; set; }

    /// <summary>Whether to automatically activate recipients upon creation</summary>
    [JsonProperty("auto_activate_recipients")]
    public bool? AutoActivateRecipients { get; set; }

    /// <summary>Whether account chaining is enabled</summary>
    [JsonProperty("chain_enabled")]
    public bool? ChainEnabled { get; set; }

    /// <summary>For account chaining, URI to which submerchant is redirected after they have authorized you (the master merchant) to make API calls on their behalf</summary>
    [JsonProperty("chain_return_uri")]
    public string? ChainReturnUri { get; set; }

    /// <summary>Whether account chaining is allowed</summary>
    [JsonProperty("chaining_allowed")]
    public bool? ChainingAllowed { get; set; }

    /// <summary>Country in which account is registered as two-letter ISO 3166 code</summary>
    [JsonProperty("country")]
    public string? Country { get; set; }

    /// <summary>UTC datetime of account creation in ISO 8601 format (YYYY-MM-DDThh:mm:ssZ)</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>Currency for account as three-letter ISO 4217 code</summary>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>Account email address</summary>
    [JsonProperty("email")]
    public string? Email { get; set; }

    /// <summary>Last updated API version. Note: This is an internal API field used by the dashboard.</summary>
    [JsonProperty("last_updated_api_version")]
    public string? LastUpdatedApiVersion { get; set; }

    /// <summary>Object specifying the metadata keys to include in data exports using the Dashboard</summary>
    [JsonProperty("metadata_export_keys")]
    public AccountMetadataExportKeys? MetadataExportKeys { get; set; }

    /// <summary>TBD</summary>
    [JsonProperty("paas_enabled")]
    public bool? PaasEnabled { get; set; }

    /// <summary>TBD</summary>
    [JsonProperty("restricted_recipient_management")]
    public bool? RestrictedRecipientManagement { get; set; }

    /// <summary>Currencies supported for credit and debit card charges by the country in which the account was registered. Enable multi-currency to use currencies other than your account currency. Different payment methods may support different currencies</summary>
    [JsonProperty("supported_currencies")]
    public List<string>? SupportedCurrencies { get; set; }

    /// <summary>The account team identifier matching /acct(_test)?_[0-9a-z]+/. Teams are used to grant access to the account to other individuals and give them further administrative and/or technical roles by editing their profiles</summary>
    [JsonProperty("team")]
    public string? Team { get; set; }

    /// <summary>The configuration for fund transfer. This configuration is set on the admin dashboard for each merchant or a PSP.</summary>
    [JsonProperty("transfer_config")]
    public AccountTransferConfig? TransferConfig { get; set; }

    /// <summary>URI to which account events are pushed. See Webhooks and Events</summary>
    [JsonProperty("webhook_uri")]
    public string? WebhookUri { get; set; }

    /// <summary>Whether merchant absorbs the interest for installment payments by default. Note: can be overridden for a given charge or source by passing the zero_interest_installments parameter on charge or source creation</summary>
    [JsonProperty("zero_interest_installments")]
    public bool? ZeroInterestInstallments { get; set; }
}
