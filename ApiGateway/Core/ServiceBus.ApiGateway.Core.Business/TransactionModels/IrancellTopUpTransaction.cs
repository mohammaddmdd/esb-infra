using System;

namespace ServiceBus.ApiGateway.Core.Business.TransactionModels
{
    [Serializable]
    public class IrancellTopUpTransaction : TransactionObject
    {
        public string TransactionId { get; set; }
        public string RefillTransactionId { get; set; }
        public string Amount { get; set; }
        public string MobileNumber { get; set; }
        public string TransactionDate { get; set; }
        public string ChargeType { get; set; }
        public string TerminalType { get; set; }
        public string TerminalName { get; set; }
        public bool IsSuccess { get; set; }
        public string ErrorCode { get; set; }
        public string Message { get; set; }

        //for Topup RayanMehr
        public string EchargeId { get; set; }
        public string UserTid { get; set; }
        public string ReferenceId { get; set; }
    }
}
