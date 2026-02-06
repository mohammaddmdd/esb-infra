using System;

namespace ServiceBus.ApiGateway.Core.Business.TransactionModels
{
    [Serializable]
    public class CurrencyExchangeTransaction : TransactionObject
    {
        public bool IsSuccess { get; set; }
        public string Id { get; set; }
        public string Message { get; set; }
        public string ErrorCode { get; set; }
        public string TransactionId { get; set; }
        public string ExchangeType { get; set; }
        public string ReceivedExchangeRate { get; set; }
        public string PaymentExchangeRate { get; set; }
        public string ReceivedCurrencyAmount { get; set; }
        public string PaymentCurrencyAmount { get; set; }
        public string SourceReceivedType { get; set; }
        public string SourcePaymentType { get; set; }
        public string SourceReceivedNumber { get; set; }
        public string SourcePaymentNumber { get; set; }
        public string BranchCode { get; set; }
        public string TransactionCode { get; set; }
    }
}