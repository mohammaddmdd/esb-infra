using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.In.BillCharge.InquiryTransactionFromDb.Helpers
{
    public class BillCommandGenerator
    {
        public static string CreateCommand(DbKind dbKind)
        {
            if (dbKind == DbKind.Sql)
            {
                return $@"SELECT  bill.[Guid] ,
                              BillId, 
                              PaymentId, 
                              OrganizationType,
                              [Period],
                              CompanyCode,
                              bill.TransactionType,
                              bill.IsSuccess,
                              trx.[State],
                              bill.TraceNo,
                              bill.ReferenceNo
                     FROM [Transaction].Transactions as trx with(Nolock) left join [Transaction].BillChargeTransactions as bill  on trx.TransactionId = bill.TransactionId 
                     WHERE trx.TransactionId=@p_transactionId";
            }
            else if (dbKind == DbKind.Oracle)
            {
                return $@"SELECT 
                        billchargetransactions.GUID ,
                        BILLID ,
                        PAYMENTID,
                        ORGANIZATIONTYPE,
                        PERIOD, 
                        COMPANYCODE,
                        billchargetransactions.TRANSACTIONTYPE,
                        billchargetransactions.ISSUCCESS,
                        transactions.STATE,
                        billchargetransactions.TRACENO,
                        billchargetransactions.REFERENCENO
                        FROM TRANSACTION.transactions  JOIN TRANSACTION.billchargetransactions ON TRANSACTIONS.TRANSACTIONID = billchargetransactions.TRANSACTIONID 
                        WHERE TRANSACTIONS.TRANSACTIONID =:p_transactionId";

            }
            else
                throw new MediatorException("InvalidDbType", 0);

        }
    }
}