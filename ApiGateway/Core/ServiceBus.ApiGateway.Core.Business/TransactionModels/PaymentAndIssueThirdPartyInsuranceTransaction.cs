using System;


namespace ServiceBus.ApiGateway.Core.Business.TransactionModels
{
    [Serializable]
    public class PaymentAndIssueThirdPartyInsuranceTransaction : TransactionObject
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        public string ErrorCode { get; set; }
        public string PaymentId { get; set; }
        public int DestCommandID { get; set; }
        public string CardNumber { get; set; }
        public string BillIdentificationArg { get; set; }
        public string PaymentIdentificationArg { get; set; }
        public string Terminal { get; set; }
        public string TransactionId { get; set; }
        public decimal Amount { get; set; }
        public string SeqNumber { get; set; }
        public string RefrenceNumber { get; set; }
        public DateTime? TransDate { get; set; }
    }
}





