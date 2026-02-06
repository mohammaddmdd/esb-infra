

namespace Mediator.In.Core.GetTransactionInformation.Commands
{
    public class PayaCommand
	{
		public static string Create()
		{
			return @"Select	CreateDateTime As TransactionDate,
							TransactionCode,
							TransactionStatus = @State,
							TransactionKind = @TransactionKindStep									
				From	[Transaction].PayaTransactions With (NOLOCK) 
				Where	TransactionId = @TransactionId and IsSuccess=1 and TransactionType=10006 ";
		}
	}
}
