namespace Mediator.Ex.Inquiry.TransactionById.Models.Commands
{
    public class ChargingCommand
    {
		public static string Create()
		{
			return @"Select	
							IsSuccess,
							SerialNum,
							Pin,
							ReceivedDt,
							TraceNo,
							ReferenceNo,
							Guid,							
							TerminalId															
				From	[Transaction].[ChargingTransactions]
				Where	TransactionId = @TransactionId";
		}
	}
}
