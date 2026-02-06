using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Tax.SettlementInquiryByTaxId.Models.SubModels
{
    public class Data
    {
        [JsonProperty("executionStatus")]
        public bool? ExecutionStatus { get; set; }

        [JsonProperty("errorMessages")]
        public string ErrorMessages { get; set; }

        [JsonProperty("code")]
        public long? Code { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("fields")]
        public List<object> Fields { get; set; }

        [JsonProperty("response")]
        public DataResponse DataResponse { get; set; }
    }
}
