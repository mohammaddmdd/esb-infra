

namespace Mediator.In.Core.GetTransactionInformation.Commands
{
    public class SatnaCommand
	{
		public static string Create()
		{
			return @"Select	CreateDateTime As TransactionDate,
							TransactionCode,
							TransactionStatus = @State,
							TransactionKind = @TransactionKindStep									
				From	[Transaction].SatnaTransactions With (NOLOCK) 
				Where	TransactionId = @TransactionId and IsSuccess=1 and TransactionType=10007 ";
		}
	}
}
