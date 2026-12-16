using Newtonsoft.Json;

namespace PaymentProviders.Api.Omise.Models;

/// <summary>Defines the min/max charge amount as well as the installment amount that merchants can process.</summary>
public class CapabilityLimits
{
    [JsonProperty("charge_amount")]
    public CapabilityLimitsChargeAmount? ChargeAmount { get; set; }

    [JsonProperty("transfer_amount")]
    public CapabilityLimitsTransferAmount? TransferAmount { get; set; }

    [JsonProperty("installment_amount")]
    public CapabilityLimitsInstallmentAmount? InstallmentAmount { get; set; }
}
