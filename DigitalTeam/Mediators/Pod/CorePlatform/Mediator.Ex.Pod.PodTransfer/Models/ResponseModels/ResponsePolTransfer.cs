using Newtonsoft.Json;

namespace Mediator.Ex.Pod.PodTransfer.Models.ResponseModels
{
    public class ResponsePolTransfer
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("srcToolCode")]
        public string SrcToolCode { get; set; }

        [JsonProperty("srcToolId")]
        public string SrcToolId { get; set; }

        [JsonProperty("referenceId")]
        public string ReferenceId { get; set; }

        [JsonProperty("sendingDate")]
        public string SendingDate { get; set; }

        [JsonProperty("doneDate")]
        public string DoneDate { get; set; }

        [JsonProperty("transactionId")]
        public string TransactionId { get; set; }
    }
}
