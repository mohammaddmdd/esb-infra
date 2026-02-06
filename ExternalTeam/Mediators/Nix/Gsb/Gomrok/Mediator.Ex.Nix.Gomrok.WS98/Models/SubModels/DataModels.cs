using Newtonsoft.Json;

namespace Mediator.Ex.Nix.Gomrok.WS98.Models.SubModels
{
    public class Data
    {
        [JsonProperty("InquiryResponse")]
        public bool? InquiryResponse { get; set; }

        [JsonProperty("BankGuaranteeNo")]
        public string BankGuaranteeNo { get; set; }

        [JsonProperty("Description")]
        public string Description { get; set; }

        [JsonProperty("ErrorCode")]
        public long? ErrorCode { get; set; }

        [JsonProperty("ErrorMessage")]
        public string ErrorMessage { get; set; }                
    }    
}
