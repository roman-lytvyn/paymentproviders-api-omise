namespace PaymentProviders.Api.Omise.Models;

/// <summary>One of: a. pre_auth: Pre-authorization occurs when the merchant requests initial authorization for an estimated amount, typically when the final transaction amount is unknown or subject to change. This allows the merchant to reserve the maximum potential amount and provides flexibility to decrease the initially authorized amount at a later stage before capturing the payment. Read more about partial capture. b. final_auth: Final authorization occurs when the merchant and customer agree on the final amount of the transaction in advance, and will make no adjustments to the authorized amount. In t</summary>
public static class ChargesCreateRequestAuthorizationType
{
    public const string PreAuth = "pre_auth";

    public const string FinalAuth = "final_auth";
}
