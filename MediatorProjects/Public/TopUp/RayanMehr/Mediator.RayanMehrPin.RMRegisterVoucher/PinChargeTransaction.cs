using System;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;

namespace Mediator.RayanMehrPin.RMRegisterVoucher
{
    [Serializable]
    public class PinChargeTransaction : TransactionObject
    {
        public string TransactionId { get; set; }
        public long ReferenceId { get; set; }
        public string NationalCode { get; set; }
        public int Count { get; set; }
        public int ProductId { get; set; }
        public string UserTid { get; set; }
        public string MobileNumber { get; set; }
        public bool IsSuccess { get; set; }
        public string ErrorCode { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public string EChargeId { get; set; }
        public List<PinChargeVoucher> PinChargeVouchers { get; set; }
    }

    [Serializable]
    public class PinChargeVoucher
    {
        public string Pin { get; set; }
        public string Serial { get; set; }
    }
}
