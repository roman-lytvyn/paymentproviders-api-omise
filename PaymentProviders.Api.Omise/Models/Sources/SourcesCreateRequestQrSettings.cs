using Newtonsoft.Json;

namespace PaymentProviders.Api.Omise.Models;

public class SourcesCreateRequestQrSettings
{
    /// <summary>The image format for the QR code</summary>
    /// <seealso cref="SourcesCreateRequestQrSettingsImageType"/>
    [JsonProperty("image_type")]
    public string? ImageType { get; set; }
}
