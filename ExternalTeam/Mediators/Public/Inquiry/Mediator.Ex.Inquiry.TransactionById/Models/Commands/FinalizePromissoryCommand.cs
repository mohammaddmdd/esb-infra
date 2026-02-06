namespace Mediator.Ex.Inquiry.TransactionById.Models.Commands
{
    public class FinalizePromissoryCommand
    {
        public static string Create()
        {
            return @"SELECT TOP 1 T.State AS Status,
						FP.PromissoryId,
						FP.MultiSignedPdf,
						ST.TransactionId,
						FORMAT (ST.CreateDateTime, 'yyyy/MM/dd hh:mm:ss')	As TransactionDate,
						ST.UserReferenceNumber,
						ST.TransactionCode											
				FROM [Transaction].[Transactions] AS T
				LEFT JOIN [Transaction].[SatnaTransactions] AS ST ON T.TransactionId = ST.TransactionId
				LEFT JOIN [Transaction].[FinalizePublishPromissoryTransactions] AS FP ON T.TransactionId = FP.TransactionId
				WHERE	FP.TransactionId = @TransactionId
				ORDER BY ST.CreateDateTime DESC,FP.CreateDateTime DESC";
        }
    }
}
