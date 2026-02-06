using System;


namespace ServiceBus.ApiGateway.Core.Business.TransactionModels
{
    public class PayaSatnaAsyncTransaction : TransactionObject
    {
        public string TransactionId { get; set; }
        public string SourceDepositNumber { get; set; }
        public string CustomerNumber { get; set; }
        public string ReceiverFullName { get; set; }
        public string DestinationIBAN { get; set; }
        public string TransactionDate { get; set; }
        public bool? IsAutoVerify { get; set; }
        public string Description { get; set; }
        public string TransactionBillNumber { get; set; }
        public string NationalCode { get; set; }
        public long Amount { get; set; }
        public string EndToEndId { get; set; }
        public Boolean IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string ErrorCode { get; set; }
        public string Message { get; set; }
    }
}

