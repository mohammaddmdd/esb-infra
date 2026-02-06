namespace Mediator.Ex.Inquiry.TransactionById.Models.Commands
{
    public class BillPaymentCommand
    {
        public static string Create()
        {
            return @"Select	MaskCardNumber					        As Cardnumber,
						IsSuccess,
						SeqNumber,
						ReferenceNumber,
						FORMAT (TransDate, 'yyyy/MM/dd hh:mm:ss')	As TransDate,
						BillIdentificationArg						As BillIdentification,
						PaymentIdentificationArg					As PaymentIdentification,
						Terminal,
						TransactionType = @TransactionKindStep
				From	[Transaction].BillPaymentTransactions
				Where	TransactionId = @TransactionId";
        }
    }
}
