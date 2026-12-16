using Newtonsoft.Json;

namespace PaymentProviders.Api.Omise.Models;

public class BankAccount
{
    /// <summary>The string bank_account.</summary>
    [JsonProperty("object")]
    public string? Object { get; set; }

    /// <summary>Whether this is a live (true) or test (false) bank account.</summary>
    [JsonProperty("livemode")]
    public bool? Livemode { get; set; }

    /// <summary>Account number</summary>
    [JsonProperty("account_number")]
    public string? AccountNumber { get; set; }

    /// <summary>Bank code.</summary>
    [JsonProperty("bank_code")]
    public string? BankCode { get; set; }

    /// <summary>Branch code (Japan only).</summary>
    [JsonProperty("branch_code")]
    public string? BranchCode { get; set; }

    /// <summary>Bank account brand name.</summary>
    [JsonProperty("brand")]
    public string? Brand { get; set; }

    /// <summary>UTC datetime of bank account creation in ISO 8601 format (YYYY-MM-DDThh:mm:ssZ).</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>Last four (4) digits of bank account number.</summary>
    [JsonProperty("last_digits")]
    public string? LastDigits { get; set; }

    /// <summary>Bank account holder name. For Japanese bank accounts, see notes on entering bank account holder names.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>Type of bank account. One of normal or current. (Japan only)</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }
}
