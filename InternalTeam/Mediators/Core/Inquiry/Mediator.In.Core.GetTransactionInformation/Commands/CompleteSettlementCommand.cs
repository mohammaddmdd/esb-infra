

using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.GetTransactionInformation.Commands
{
    public class CompleteSettlementCommand
    {
		public static string Create()
		{
            return @"Select	CreateDateTime As TransactionDate,
							TransactionStatus = @State,
							toolcode as TransactionKind   									
				From	[Transaction].CompleteSettlementTransactions With (NOLOCK) 
				Where	TransactionId = @TransactionId and IsSuccess=1 ";
		}
	}
}
