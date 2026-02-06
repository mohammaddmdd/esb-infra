using Newtonsoft.Json;

namespace Mediator.In.Charging.ShopPurchaseWithFinancial.SelfCall.Models
{
    public class ShopTopUpChargePurchaseResponseModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ShopTopUpChargePurchaseResultData ResultData { get; set; }
    }

    public class ShopTopUpChargePurchaseResultData
    {
        public string TransactionId { get; set; }
        public string ClientGuid { get; set; }
        public string TransactionDate { get; set; }
        public string TerminalType { get; set; }
        public string ChargeType { get; set; }
        public string Amount { get; set; }
        public string MobileNumber { get; set; }
        public string NationalCode { get; set; }
        public string PAN { get; set; }
        public string EchargeId { get; set; }
        public string TraceNo { get; set; }
        public string ReferenceNo { get; set; }
    }
}
