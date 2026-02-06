using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.SabteAhval.DeathInquiryDownload.Models.SubModels
{
    public class DownloadResult
    {
        [JsonProperty("filename")]
        public string FileName { get; set; }

        [JsonProperty("data")]
        public string Data { get; set; }

        [JsonProperty("index")]
        public string Index { get; set; }

        [JsonProperty("errMsg")]
        public string ErrorMessage { get; set; }
    }
}
