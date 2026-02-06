using Newtonsoft.Json;

namespace Mediator.Ex.Topup.Ebtekar.SaleStatus.Models
{
    public class Response
    {
        [JsonProperty("errorMsg")]
        public string ErrorMessage { get; set; }

        [JsonProperty("result")]
        public string Result { get; set; }

        [JsonProperty("transactionID")]
        public string TransactionID { get; set; }
    }
}
