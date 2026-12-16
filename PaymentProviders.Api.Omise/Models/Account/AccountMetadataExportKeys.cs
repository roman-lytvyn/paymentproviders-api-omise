using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Omise.Models;

/// <summary>Object specifying the metadata keys to include in data exports using the Dashboard</summary>
public class AccountMetadataExportKeys
{
    [JsonProperty("charge")]
    public List<string>? Charge { get; set; }
}
