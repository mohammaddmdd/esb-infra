using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.IpgApi.GetTransactionStatusById
{

    public class ResultData
    {
        public long Amount { get; set; }
        public string MaskedCardNumber { get; set; }
        public string ClientIP { get; set; }
        public long ReferenceNumber { get; set; }
        public long SeqCounter { get; set; }
        public string TransactionId { get; set; }
        public long TermID { get; set; }
        public string UnqReferenceNumber { get; set; }
        public string TransactionDate { get; set; }
        public string TransKind { get; set; }
        public string State { get; set; }
    }
    public class IpgResponse
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public List<ResultData> ResultData { get; set; }
    }
}
