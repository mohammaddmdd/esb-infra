using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.SabteAhval.DeathInquiryDownload.Models.SubModels
{
    public class Data
    {
        [JsonProperty("downloadResponse")]
        public DownloadResponse DownloadResponse { get; set; }

        [JsonProperty("Fault")]
        public Fault Fault { get; set; }
    }
}
