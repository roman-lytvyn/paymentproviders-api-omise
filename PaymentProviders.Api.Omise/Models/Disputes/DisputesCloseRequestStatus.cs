namespace PaymentProviders.Api.Omise.Models;

/// <summary>The desired dispute closure status. One of won or lost.</summary>
public static class DisputesCloseRequestStatus
{
    public const string Won = "won";

    public const string Lost = "lost";
}
