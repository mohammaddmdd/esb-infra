using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Refahi.DownloadPrivateFile.Models.SubModels
{
    public class ResultResponse
    {
        [JsonProperty("data")]
        public Data Data { get; set; }

        [JsonProperty("status")]
        public Status Status { get; set; }
    }
}
