using Newtonsoft.Json;

namespace Test.Unit.Mediators.Cbi.Pichak.DynamicInfoInquiry.Models
{
    public class OutputRequest
    {
        [JsonProperty("sayadId")]
        public string SayadId { get; set; }

        [JsonProperty("amount")]
        public long Amount { get; set; }

        [JsonProperty("dueDate")]
        public string DueDate { get; set; }

        [JsonProperty("idCode")]
        public string IdCode { get; set; }

        [JsonProperty("idType")]
        public int IdType { get; set; }

    }
}
