using Newtonsoft.Json;

namespace Test.Unit.Mediators.TopUp.Ebtekar.InternetPackReserve.Models
{
    public class ResponseTest
    {
        [JsonProperty("resultCode")]
        public int? ResultCode { get; set; }

        [JsonProperty("saleId")]
        public string SaleId { get; set; }

        [JsonProperty("errorMsg")]
        public string ErrorMsg { get; set; }

        [JsonProperty("amount")]
        public long? Amount { get; set; }

        [JsonProperty("telNo")]
        public string TelNo { get; set; }

        [JsonProperty("vat")]
        public long? Vat { get; set; }

        [JsonProperty("discount")]
        public long? Discount { get; set; }

        [JsonProperty("billAmount")]
        public long? BillAmount { get; set; }

        [JsonProperty("operator")]
        public string Operator { get; set; }
    }
}
