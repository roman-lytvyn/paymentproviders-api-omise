using System.Reflection;
using PaymentProviders.Api.Omise.Webhooks;

namespace PaymentProviders.Api.Omise.IntegrationTests;

/// <summary>
/// Which event keys of <see cref="OmiseEventKeys"/> the tests cover. <see cref="Raised"/> keys are triggered in test mode
/// and read back from the events API (<see cref="WebhookEventsTests"/>); <see cref="Delivered"/> keys are also received
/// through the webhook inbox when one is configured (<see cref="WebhookDeliveryTests"/>). The others no test can have
/// Omise raise, each with the reason.
/// </summary>
public static class WebhookLimits
{
	private const string Schedules = "Raised on the dates of a schedule, which a test cannot wait for.";
	private const string Transfers = "Raised when a transfer fails or is updated by Omise, which test mode does not do.";
	private const string Recipients = "Raised when Omise activates or deactivates a recipient after a review, which test mode does not do.";

	/// <summary>The event keys the delivery tests receive through the webhook inbox.</summary>
	public static IReadOnlyCollection<string> Delivered { get; } = new[]
	{
		OmiseEventKeys.ChargeCreate,
		OmiseEventKeys.ChargeCapture,
		OmiseEventKeys.ChargeReverse,
		OmiseEventKeys.ChargeUpdate,
		OmiseEventKeys.ChargeComplete,
		OmiseEventKeys.ChargeExpire,
		OmiseEventKeys.RefundCreate,
		OmiseEventKeys.CustomerCreate,
		OmiseEventKeys.CustomerUpdate,
		OmiseEventKeys.CustomerDestroy,
		OmiseEventKeys.CustomerUpdateCard,
		OmiseEventKeys.CardUpdate,
		OmiseEventKeys.CardDestroy,
		OmiseEventKeys.DisputeCreate,
		OmiseEventKeys.DisputeUpdate,
		OmiseEventKeys.DisputeClose,
		OmiseEventKeys.RecipientCreate,
		OmiseEventKeys.RecipientUpdate,
		OmiseEventKeys.RecipientVerify,
		OmiseEventKeys.RecipientDestroy,
		OmiseEventKeys.TransferCreate,
		OmiseEventKeys.TransferSend,
		OmiseEventKeys.TransferPay,
		OmiseEventKeys.TransferDestroy,
		OmiseEventKeys.ScheduleCreate,
		OmiseEventKeys.ScheduleDestroy
	};

	/// <summary>The event keys the events tests trigger and find in the events API.</summary>
	public static IReadOnlyCollection<string> Raised { get; } = new[]
	{
		OmiseEventKeys.ChargeCreate,
		OmiseEventKeys.ChargeCapture,
		OmiseEventKeys.ChargeReverse,
		OmiseEventKeys.ChargeUpdate,
		OmiseEventKeys.ChargeComplete,
		OmiseEventKeys.ChargeExpire,
		OmiseEventKeys.RefundCreate,
		OmiseEventKeys.CustomerCreate,
		OmiseEventKeys.CustomerUpdate,
		OmiseEventKeys.CustomerUpdateCard,
		OmiseEventKeys.CustomerDestroy,
		OmiseEventKeys.CardUpdate,
		OmiseEventKeys.CardDestroy,
		OmiseEventKeys.DisputeCreate,
		OmiseEventKeys.DisputeUpdate,
		OmiseEventKeys.DisputeClose,
		OmiseEventKeys.RecipientCreate,
		OmiseEventKeys.RecipientUpdate,
		OmiseEventKeys.RecipientVerify,
		OmiseEventKeys.RecipientDestroy,
		OmiseEventKeys.TransferCreate,
		OmiseEventKeys.TransferSend,
		OmiseEventKeys.TransferPay,
		OmiseEventKeys.TransferDestroy,
		OmiseEventKeys.ScheduleCreate,
		OmiseEventKeys.ScheduleDestroy
	};

	public static IReadOnlyDictionary<string, string> Reasons { get; } = new Dictionary<string, string>
	{
		[OmiseEventKeys.CustomerDestroyCard] = "Not raised when a card is deleted: Omise raises customer.update.card and card.destroy instead.",
		[OmiseEventKeys.CardCreate] = "Not raised when a card is saved to a customer through the API: Omise raises customer.update.card instead.",
		[OmiseEventKeys.LinkCreate] = "The Payment Links API has been sunset by Omise.",
		[OmiseEventKeys.RecipientActivate] = Recipients,
		[OmiseEventKeys.RecipientDeactivate] = Recipients,
		[OmiseEventKeys.ScheduleExpire] = Schedules,
		[OmiseEventKeys.ScheduleExpiring] = Schedules,
		[OmiseEventKeys.ScheduleSuspend] = Schedules,
		[OmiseEventKeys.TransferFail] = Transfers,
		[OmiseEventKeys.TransferUpdate] = Transfers
	};

	/// <summary>Every event key constant of the library, so that a new one cannot be left out.</summary>
	public static IEnumerable<string> LibraryKeys() =>
		typeof(OmiseEventKeys).GetFields(BindingFlags.Public | BindingFlags.Static).Select(field => (string)field.GetRawConstantValue()!);
}
