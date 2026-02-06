using Newtonsoft.Json;

namespace Test.Unit.Mediators.TopUp.Ebtekar.SaleStatus.Models
{
    public class ResponseTest
    {
        [JsonProperty("errorMsg")]
        public string ErrorMessage { get; set; }

        [JsonProperty("result")]
        public string Result { get; set; }

        [JsonProperty("transactionID")]
        public string TransactionID { get; set; }
    }
}
