using Newtonsoft.Json;

namespace Mediator.Ex.Nix.SabteAhval.DeathInquiryDownload.Models.SubModels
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

        [JsonProperty("serviceStatus")]
        public List<ServiceStatus> ServiceStatus { get; set; }
    }
}
