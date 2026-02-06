using Newtonsoft.Json;

namespace Mediator.In.Charging.ShopPurchaseWithFinancial.SelfCall.Models
{
    public class InquiryTransactionsDetailsResponseModel
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public InquiryTransactionsDetailsResultData ResultData { get; set; }
    }

    public class InquiryTransactionsDetailsResultData
    {
        public string Guid { get; set; }
        public string OrigRSCode { get; set; }
        public string ReverseState { get; set; }
        public string TraceNo { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string PAN { get; set; }
        public string TransactionState { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string TerminalType { get; set; }
        public string OrigGuid { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Amount { get; set; }
        public string ReceivedDt { get; set; }
        public string ReferenceNo { get; set; }
        public string FeeAmount { get; set; }
    }
}
