using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Gomrok.WS93.Models.SubModels
{
    public class Data
    {
        [JsonProperty("errorCode")]
        public long? ErrorCode { get; set; }

        [JsonProperty("errorMessage")]
        public string ErrorMessage { get; set; }

        [JsonProperty("data")]
        public InnerData InnerData { get; set; }
    }

    public class InnerData
    {
        [JsonProperty("result")]
        public bool? Result { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("financialCode")]
        public string FinancialCode { get; set; }

        [JsonProperty("payeeAccountNumber")]
        public string PayeeAccountNumber { get; set; }                              
    }
}
