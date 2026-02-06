using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.TransactionModels
{
    [Serializable]
    public class DepositStateChangesTransaction : TransactionObject
    {
        public int Organization { get; set; }
        public string LetterNumber { get; set; }
        public int PersonType { get; set; }
        public string PersonCode { get; set; }
        public decimal BlockAmount { get; set; }
        public decimal? BlockedAmount { get; set; }
        public string AccountNumber { get; set; }
        public string DueDate { get; set; }
        public string ErrorCode { get; set; }
        public string TransactionCode { get; set; }
        public string TransactionId { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public string BlockLetterNumber { get; set; }
        public string LetterCause { get; set; }
        public string BlockTypes { get; set; }
        public string BlockOrUnBlockLetterId { get; set; }
        public string Port { get; set; }
        /// <summary>
        /// کد پیگیری سیاق
        /// </summary>
        public long? TrackingCode { get; set; }

        public string Password { get; set; }
        public string TraceNumber { get; set; }
        public string DepositTraceNumber { get; set; }
        public string WithdrawTraceNumber { get; set; }
    }
}
