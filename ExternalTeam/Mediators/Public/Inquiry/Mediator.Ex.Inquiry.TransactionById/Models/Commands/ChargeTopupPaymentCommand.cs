
namespace Mediator.Ex.Inquiry.TransactionById.Models.Commands
{
    public class ChargeTopupPaymentCommand
    {
		public static string Create()
		{
			return @"Select	MaskCardNumber							As	Cardnumber,
							IsSuccess,
							SeqNumber,
							ReferenceNumber,
							FORMAT (TransDate, 'yyyy/MM/dd hh:mm:ss')	As TransDate,
							UnqReferenceNumber,
							Terminal,
							ChargeCompany,
							CardAmount,
							Mobile,
							TransactionType = @TransactionKindStep									
				From	[Transaction].ChargeTopupPaymentTransactions
				Where	TransactionId = @TransactionId";
		}
	}
}
