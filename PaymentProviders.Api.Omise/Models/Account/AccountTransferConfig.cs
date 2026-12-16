using Newtonsoft.Json;

namespace PaymentProviders.Api.Omise.Models;

/// <summary>The configuration for fund transfer. This configuration is set on the admin dashboard for each merchant or a PSP.</summary>
public class AccountTransferConfig
{
    [JsonProperty("min_transfer_amount")]
    public string? MinTransferAmount { get; set; }

    [JsonProperty("max_transfer_amount")]
    public decimal? MaxTransferAmount { get; set; }

    [JsonProperty("is_payout_enabled")]
    public bool? IsPayoutEnabled { get; set; }
}
