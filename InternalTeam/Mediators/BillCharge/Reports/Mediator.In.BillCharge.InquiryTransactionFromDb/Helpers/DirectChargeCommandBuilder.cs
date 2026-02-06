using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.In.BillCharge.InquiryTransactionFromDb.Helpers
{
    public class DirectChargeCommandBuilder
    {
        public static string CreateCommand(DbKind dbKind)
        {
            if (dbKind == DbKind.Sql)
            {
                return $@"SSELECT 
                        [GUID],                                          
                        TRANSACTIONTYPE,
                        ISSUCCESS,
                        [STATE], 
                        TRACENO, 
                        REFERENCENO 
                        FROM [TRANSACTION].transactions  JOIN [TRANSACTION].BcpTopupTransactions ON TRANSACTIONS.TRANSACTIONID = BcpTopupTransactions.TRANSACTIONID 
                        WHERE TRANSACTIONS.TRANSACTIONID = @p_transactionId";
            }
            else if (dbKind == DbKind.Oracle)
            {
                return $@"SELECT 
                        bcptopuptransactions.GUID,                                          
                        bcptopuptransactions.TRANSACTIONTYPE,
                        bcptopuptransactions.ISSUCCESS,
                        transactions.STATE, 
                        bcptopuptransactions.TRACENO, 
                        bcptopuptransactions.REFERENCENO 
                        FROM TRANSACTION.transactions  JOIN TRANSACTION.bcptopuptransactions ON TRANSACTIONS.TRANSACTIONID = bcptopuptransactions.TRANSACTIONID 
                        WHERE TRANSACTIONS.TRANSACTIONID =:p_transactionId";
            }
            else
                throw new MediatorException("InvalidDbType", 0);

        }
    }
}
