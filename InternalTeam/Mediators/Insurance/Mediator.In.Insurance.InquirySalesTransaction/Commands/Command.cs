

using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.In.Insurance.InquirySalesTransaction.Commands
{
    public class Command
    {
        public static string GenerateCommand(string dbKind)
        {


            if (dbKind.ToLower() == "sql")
            {
                return CreateSqlCommandRequest();
            }
            else if (dbKind.ToLower() == "oracle")
            {
                return CreateOracleCommandRequest();
            }
            else
                throw new MediatorException("InvalidDbTypeInOptions", 0);
        }

        private static string CreateSqlCommandRequest()
        {
            return @$" Select  [State], InsertDate As TransactionDate,ResponseBody  from [Transaction].Transactions With (NOLOCK) Where TransactionId = @p_transactionId ";

        }

        private static string CreateOracleCommandRequest()
        {
            return $@"SELECT  State, InsertDate As TransactionDate,ResponseBody  FROM TRANSACTION.transactions WHERE TransactionId =:p_transactionId";
        }

    }
}
