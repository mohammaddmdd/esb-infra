
namespace Mediator.In.Core.GetTransactionInformation.Commands
{
    public class IssueDocumentCommand
    {
		public static string Create()
		{
			return @"Select	DocNumber	As	DocumentNumber ,
							CreateDateTime As TransactionDate,
							TransactionCode,
							TransactionStatus = @State,
							TransactionKind = @TransactionKindStep									
				From	[Transaction].IssueTransaction With (NOLOCK) 
				Where	TransactionId = @TransactionId and IsSuccess=1 and TransactionType= 10004 ";
		}
	}
}
