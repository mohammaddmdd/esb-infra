
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace Mediator.Ex.Ahkam.CalcOrder.Models
{
    public class ExternalDbCommand
    {
        public static string GetTrxFromSql()
        {
            return @$"SELECT TRANSACTIONID,REQUESTBODY,STATE,INSERTDATE,ESBRESPONSERSCODE RSCODE,TRANSACTIONKINDSTEP FROM [TRANSACTION].TRANSACTIONS WHERE TRANSACTIONID=@TRANSACTIONID";
        }

        public static string GetTrxFromOracle()
        {
            return @$"SELECT TRANSACTIONID,REQUESTBODY,STATE,INSERTDATE,ESBRESPONSERSCODE RSCODE,TRANSACTIONKINDSTEP FROM TRANSACTION.TRANSACTIONS WHERE TRANSACTIONID=:TRANSACTIONID";
        }
    }
    public class ExternalTransactionResponse
    {
        public string TransactionId { get; set; }

        public TransactionState? State { get; set; }

        public DateTime InsertDate { get; set; }

        public string RequestBody { get; set; }

        public int? RsCode { get; set; }

        public string TransactionKindStep { get; set; }
    }
}
