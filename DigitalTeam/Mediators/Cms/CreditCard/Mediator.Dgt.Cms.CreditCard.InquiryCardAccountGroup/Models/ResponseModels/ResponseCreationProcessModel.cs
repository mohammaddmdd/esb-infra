using Newtonsoft.Json;

namespace Mediator.Dgt.Cms.CreditCard.InquiryCardAccountGroup.Models.ResponseModels
{
    public class ResponseCreationProcess
    {
        [JsonProperty("row")]
        public long? Row { get; set; }

        [JsonProperty("cardAccountCreationProcessType")]
        public long? CardAccountCreationProcessType { get; set; }

        [JsonProperty("priority")]
        public long? Priority { get; set; }

        [JsonProperty("mandatory")]
        public bool? Mandatory { get; set; }

        [JsonProperty("nextCreationProcessType")]
        public long? NextCreationProcessType { get; set; }
    }
}
