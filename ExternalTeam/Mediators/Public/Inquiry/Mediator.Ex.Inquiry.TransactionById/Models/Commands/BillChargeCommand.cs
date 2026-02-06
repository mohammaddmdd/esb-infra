namespace Mediator.Ex.Inquiry.TransactionById.Models.Commands
{
    public class BillChargeCommand
    {
		public static string Create()
		{
			return @"Select	
							IsSuccess,
							BillId,
							PaymentId,
							ReceivedDt,
							PAN,
							ReferenceNo,
							TraceNo,							
							OrganizationType,															
							TerminalType,
							Amount,
							Period,
							FileNumber,
							TerminalId,
							Guid
				From	[Transaction].[BillChargeTransactions]
				Where	TransactionId = @TransactionId";
		}
	}
}
