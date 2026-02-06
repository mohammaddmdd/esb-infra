using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Refahi.UploadCsvFile.Models.SubModels
{
    public class ObjectResponse 
    {
        [JsonProperty("data")]
        public Data Data { get; set; }

        [JsonProperty("status")]
        public Status Status { get; set; }
    }

    public class StringResponse
    {
        [JsonProperty("data")]
        public string Data { get; set; }

        [JsonProperty("status")]
        public Status Status { get; set; }
    }
}
