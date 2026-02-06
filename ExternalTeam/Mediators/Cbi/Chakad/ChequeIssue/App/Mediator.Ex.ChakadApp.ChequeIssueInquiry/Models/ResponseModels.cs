using System;

namespace Mediator.Ex.ChakadApp.ChequeIssueInquiry.Models
{
    public class Response
    {
        public string TransactionId { get; set; }

        public string SayadId { get; set; }

        public string ErrorCode { get; set; }

        public DateTime? RegisterTransactionDate { get; set; }

        public DateTime? TransactionDate { get; set; }

        public int? TransactionState { get; set; }

        public object EsbResponseBody { get; set; }
    }
}
