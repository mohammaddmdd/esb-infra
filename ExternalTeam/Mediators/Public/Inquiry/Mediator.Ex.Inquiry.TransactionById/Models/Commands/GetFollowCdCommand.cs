namespace Mediator.Ex.Inquiry.TransactionById.Models.Commands
{
    internal class GetFollowCdCommand
    {
        public static string Create()
        {
            return @"SELECT TOP 1 FollowCodeResponse AS FollowCode																						 
					 FROM [Transaction].[GetFollowCdTransactions]				
					 WHERE	TransactionId = @TransactionId
                     ORDER BY InsertDate DESC";
        }        
    }
}
