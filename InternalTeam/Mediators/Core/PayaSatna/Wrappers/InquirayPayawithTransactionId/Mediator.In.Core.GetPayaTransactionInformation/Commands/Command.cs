

using Mediator.In.Core.GetPayaTransactionInformation.Models;

namespace Mediator.In.Core.GetTransactionInformation.Commands
{
    public class Command
    {
        public static string CreateSqlCommandRequest(InputRequestModel inputRequestModel)
        {
            string command = string.Empty;
            if (!string.IsNullOrEmpty(inputRequestModel.TransactionId))
                command = @$"select * from [Transaction].PayaTransactions With (NOLOCK) Where	TransactionId = @Param";
            else if (!string.IsNullOrEmpty(inputRequestModel.TransactionCode))
                command = @$"select * from [Transaction].PayaTransactions With (NOLOCK) Where	TransactionCode = @Param";
            return command;
        }

        public static string CreateOracleCommandRequest(InputRequestModel inputRequestModel)
        {
            string command = string.Empty;
            if (!string.IsNullOrEmpty(inputRequestModel.TransactionId))
                command = @$"select * from Transaction.PayaTransactions  Where	TransactionId = :Param";
            else if (!string.IsNullOrEmpty(inputRequestModel.TransactionCode))
                command = @$"select * from Transaction.PayaTransactions   Where	TransactionCode = :Param";
            return command;
        }

    }
}
