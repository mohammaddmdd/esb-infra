using Newtonsoft.Json;

namespace Mediator.Dgt.ModernBanking.VBank.SearchDetails.Models.ResponseModels
{
    public class ResponsePromissoryRequirement
    {
        [JsonProperty("uniqueNumber")]
        public long UniqueNumber { get; set; }

        [JsonProperty("amount")]
        public string Amount { get; set; }

        [JsonProperty("guarantorCount")]
        public int GuarantorCount { get; set; }

        [JsonProperty("dueDate")]
        public string DueDate { get; set; }

        [JsonProperty("receiverName")]
        public string ReceiverName { get; set; }

        [JsonProperty("receiverIdCode")]
        public string ReceiverIdCode { get; set; }

        [JsonProperty("receiverIdType")]
        public int ReceiverIdType { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }
    }
}
