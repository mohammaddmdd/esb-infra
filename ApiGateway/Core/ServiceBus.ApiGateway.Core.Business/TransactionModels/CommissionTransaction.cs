using System;

namespace ServiceBus.ApiGateway.Core.Business.TransactionModels
{
    [Serializable]
    public class CommissionTransaction : TransactionObject
    {
        public string TransactionId { get; set; }
        public string DocumentitemType { get; set; }
        public string DocumentitemValue { get; set; }
        public string CommissionCode { get; set; }
        public string ReceiveOrReverse { get; set; }
        public string TransactionCode { get; set; }
        public string DocumentNumber { get; set; }
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public string ErrorCode { get; set; }
        public bool? ReturnOnlyCommissionAmount { get; set; }
    }
}
