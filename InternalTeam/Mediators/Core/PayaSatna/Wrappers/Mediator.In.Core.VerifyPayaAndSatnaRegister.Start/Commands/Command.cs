namespace Mediator.In.Core.VerifyPayaAndSatnaRegister.Start.Commands
{
    public class Command
    {
        public static string CreateSqlCommandRequest(string TransactionId)
        {
            return @$"SELECT TOP(1)	UserReferenceNumber								
				From	[Transaction].[SATNATRANSACTIONS] With (NOLOCK) 
				Where	TransactionId = '{TransactionId}' AND ISSUCCESS = 1 AND RSCODE = 1 AND TRANSACTIONTYPE = '10007'";

        }

        public static string CreateOracleCommandRequest(string TransactionId)
        {
            return $"SELECT UserReferenceNumber FROM transaction.SATNATRANSACTIONS WHERE TransactionId = '{TransactionId}' AND ROWNUM = 1 AND ROWNUM = 1 AND ISSUCCESS = 1 AND RSCODE = 1 AND TRANSACTIONTYPE = '10007'";
        }
    }
}
