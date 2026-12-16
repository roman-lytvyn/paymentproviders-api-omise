namespace PaymentProviders.Api.Omise.Webhooks;

/// <summary>The values of <c>key</c> of an event that Omise documents for the objects of the API.</summary>
public static class OmiseEventKeys
{
	public const string ChargeCreate = "charge.create";
	public const string ChargeCapture = "charge.capture";
	public const string ChargeComplete = "charge.complete";
	public const string ChargeExpire = "charge.expire";
	public const string ChargeReverse = "charge.reverse";
	public const string ChargeUpdate = "charge.update";

	public const string CustomerCreate = "customer.create";
	public const string CustomerDestroy = "customer.destroy";
	public const string CustomerUpdate = "customer.update";
	public const string CustomerUpdateCard = "customer.update.card";
	public const string CustomerDestroyCard = "customer.destroy_card";

	public const string CardCreate = "card.create";
	public const string CardDestroy = "card.destroy";
	public const string CardUpdate = "card.update";

	public const string DisputeClose = "dispute.close";
	public const string DisputeCreate = "dispute.create";
	public const string DisputeUpdate = "dispute.update";

	public const string LinkCreate = "link.create";

	public const string RecipientActivate = "recipient.activate";
	public const string RecipientCreate = "recipient.create";
	public const string RecipientDeactivate = "recipient.deactivate";
	public const string RecipientDestroy = "recipient.destroy";
	public const string RecipientUpdate = "recipient.update";
	public const string RecipientVerify = "recipient.verify";

	public const string RefundCreate = "refund.create";

	public const string ScheduleCreate = "schedule.create";
	public const string ScheduleDestroy = "schedule.destroy";
	public const string ScheduleExpire = "schedule.expire";
	public const string ScheduleExpiring = "schedule.expiring";
	public const string ScheduleSuspend = "schedule.suspend";

	public const string TransferCreate = "transfer.create";
	public const string TransferDestroy = "transfer.destroy";
	public const string TransferFail = "transfer.fail";
	public const string TransferPay = "transfer.pay";
	public const string TransferSend = "transfer.send";
	public const string TransferUpdate = "transfer.update";
}
