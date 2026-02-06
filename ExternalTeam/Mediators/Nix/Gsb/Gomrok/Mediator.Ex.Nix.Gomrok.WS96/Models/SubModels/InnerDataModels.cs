using Newtonsoft.Json;

namespace Mediator.Ex.Nix.Gomrok.WS96.Models.SubModels
{
    public class InnerData
    {
        [JsonProperty("inquiryResponse")]
        public bool? InquiryResponse { get; set; }

        [JsonProperty("result")]
        public bool? Result { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("financialCode")]
        public string FinancialCode { get; set; }

    }
}
