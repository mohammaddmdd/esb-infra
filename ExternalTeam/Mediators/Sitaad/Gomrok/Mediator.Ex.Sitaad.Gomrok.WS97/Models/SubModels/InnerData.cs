using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Gomrok.WS97.Models.Submodels
{
    public class InnerData
    {
        [JsonProperty("result")]
        public bool? Result { get; set; }

        [JsonProperty("InquiryResponse")]
        public bool? InquiryResponse { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("bankGuaranteeNo")]
        public string BankGuaranteeNo { get; set; }

        [JsonProperty("financialCode")]
        public string FinancialCode { get; set; }

    }
}
