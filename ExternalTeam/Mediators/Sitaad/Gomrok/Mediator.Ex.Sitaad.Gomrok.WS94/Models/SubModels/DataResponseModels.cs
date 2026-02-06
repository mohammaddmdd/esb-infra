using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Gomrok.WS94.Models.SubModels
{
    public class DataResponse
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
