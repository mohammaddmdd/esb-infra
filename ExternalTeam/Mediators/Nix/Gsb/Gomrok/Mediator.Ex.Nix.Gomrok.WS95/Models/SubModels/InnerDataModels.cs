using Newtonsoft.Json;

namespace Mediator.Ex.Nix.Gomrok.WS95.Models.SubModels
{
    public class InnerData
    {
        [JsonProperty("inquiryResponse")]
        public bool? InquiryResponse { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("bankGuaranteePaymentItems")]
        public object BankGuaranteePaymentItems { get; set; }
    }
}
