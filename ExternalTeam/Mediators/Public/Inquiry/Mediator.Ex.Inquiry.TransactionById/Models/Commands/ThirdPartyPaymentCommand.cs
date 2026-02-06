namespace Mediator.Ex.Inquiry.TransactionById.Models.Commands
{
    public class ThirdPartyPaymentCommand
    {
		public static string Create()
		{
			return @"Select	MaskCardNumber								As	Cardnumber,
							IsSuccess,
							SeqNumber,
							ReferenceNumber,
							FORMAT (TransDate, 'yyyy/MM/dd hh:mm:ss')	As TransDate,
							Amount,
							Terminal,
							CompanyName,
							TransactionType = @TransactionKindStep
				From	[Transaction].ThirdPartyPaymentTransactions
				Where	TransactionId = @TransactionId";
		}
	}
}
