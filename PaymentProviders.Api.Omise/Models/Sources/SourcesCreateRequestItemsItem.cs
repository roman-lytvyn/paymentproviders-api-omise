using Newtonsoft.Json;

namespace PaymentProviders.Api.Omise.Models;

public class SourcesCreateRequestItemsItem
{
    /// <summary>Selling price of the item in smallest unit of currency (type=atome)</summary>
    [JsonProperty("amount")]
    public long? Amount { get; set; }

    /// <summary>SKU/product id of the item (type=atome)</summary>
    [JsonProperty("sku")]
    public string? Sku { get; set; }

    /// <summary>Name of the item (type=atome)</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>Quantity of the item (type=atome)</summary>
    [JsonProperty("quantity")]
    public long? Quantity { get; set; }

    /// <summary>Category of the item</summary>
    [JsonProperty("category")]
    public string? Category { get; set; }

    /// <summary>Brand of the item</summary>
    [JsonProperty("brand")]
    public string? Brand { get; set; }

    /// <summary>URI of the item</summary>
    [JsonProperty("item_uri")]
    public string? ItemUri { get; set; }

    /// <summary>Image URI of the item</summary>
    [JsonProperty("image_uri")]
    public string? ImageUri { get; set; }
}
