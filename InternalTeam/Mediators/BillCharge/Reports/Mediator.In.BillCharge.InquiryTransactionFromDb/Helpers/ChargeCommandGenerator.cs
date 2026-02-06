using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.In.BillCharge.InquiryTransactionFromDb.Helpers
{
    public class ChargeCommandGenerator
    {
        public static string CreateCommand(DbKind dbKind)
        {
            if (dbKind == DbKind.Sql)
            {
                return $@"SELECT 
                        [Guid],                                          
                        CompanyCode,
                        TransactionType,
                        charge.IsSuccess,
                        trx.[STATE],
                        charge.TraceNo,
                        charge.ReferenceNo 
                        FROM [Transaction].transactions trx with(Nolock) LEFT JOIN [Transaction].ChargingTransactions charge ON trx.TransactionId = charge.TransactionId 
                        WHERE trx.TransactionId =@p_transactionId";
            }
            else if (dbKind == DbKind.Oracle)
            {
                return $@"SELECT 
                        CHARGINGTRANSACTIONS.GUID,                                          
                        COMPANYCODE,
                        CHARGINGTRANSACTIONS.TRANSACTIONTYPE,
                        CHARGINGTRANSACTIONS.ISSUCCESS,
                        transactions.STATE,
                        CHARGINGTRANSACTIONS.TRACENO,
                        CHARGINGTRANSACTIONS.REFERENCENO
                        FROM TRANSACTION.transactions  JOIN TRANSACTION.CHARGINGTRANSACTIONS ON TRANSACTIONS.TRANSACTIONID = CHARGINGTRANSACTIONS.TRANSACTIONID 
                        WHERE TRANSACTIONS.TRANSACTIONID =:p_transactionId";
            }
            else
                throw new MediatorException("InvalidDbType", 0);

        }
    }
}
