using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Gomrok.WS99.Models.SubModels
{
    public class Data
    {
        [JsonProperty("errorCode")]
        public int? ErrorCode { get; set; }

        [JsonProperty("errorMessage")]
        public string ErrorMessage { get; set; }

        [JsonProperty("data")]
        public InnerData InnerData { get; set; }
    }

    public class InnerData
    {
        [JsonProperty("inquryResponse")]
        public bool? InquiryResponse { get; set; }

        [JsonProperty("bankGuaranteeNo")]
        public string BankGuaranteeNo { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }
    }
}
