using Newtonsoft.Json;

namespace Test.Unit.Mediators.TopUp.Ebtekar.Sale.Models
{
    public class ResponseTest
    {
        [JsonProperty("transactionID")]
        public string TransactionID { get; set; }

        [JsonProperty("origResponseMessage")]
        public string OrigResponseMessage { get; set; }

        [JsonProperty("commandStatus")]
        public string CommandStatus { get; set; }

        [JsonProperty("saleID")]
        public string SaleID { get; set; }

        [JsonProperty("errorMsg")]
        public string ErrorMsg { get; set; }

        [JsonProperty("resultCode")]
        public string ResultCode { get; set; }
    }
}
