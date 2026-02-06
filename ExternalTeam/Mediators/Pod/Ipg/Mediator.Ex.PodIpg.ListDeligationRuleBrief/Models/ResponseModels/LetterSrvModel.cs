using Newtonsoft.Json;

namespace Mediator.Ex.PodIpg.ListDeligationRuleBrief.Models.ResponseModels
{
    public class LetterSrv
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("number")]
        public string Number { get; set; }

        [JsonProperty("letterDate")]
        public long? LetterDate { get; set; }

        [JsonProperty("receiptDate")]
        public long? ReceiptDate { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("cause")]
        public string Cause { get; set; }

        [JsonProperty("fileAddress")]
        public string FileAddress { get; set; }
    }
}
