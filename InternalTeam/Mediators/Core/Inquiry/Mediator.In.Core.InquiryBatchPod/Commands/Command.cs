

using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Text;

namespace Mediator.In.Core.InquiryBatchPod.Commands
{
    public class Command
    {
        public static string CreateSqlCommandRequest()
        {
            return @"Select	*   									
				From	[Transaction].CompleteSettlementTransactions With (NOLOCK) 
				Where	TransactionId in( @TransactionIds) and IsSuccess=1 and transactiontype=10065 ";
        }

        public static string CreateOracleCommandRequest(List<string> trxIds)
        {
            if (trxIds != null & trxIds.AnyNotNull())
            {
                StringBuilder sb = new StringBuilder();
                foreach (string trxId in trxIds)
                    sb.Append(trxId+ ",");
               
                return $"select * from table(transaction.GETPODTRANSACTIONINFORMATION(transaction.TransactionIdList_varray({sb.ToSafeString().TrimEnd(',')})))";
            }
            else throw new Exception("TrxId is empty");

        }

    }
}
