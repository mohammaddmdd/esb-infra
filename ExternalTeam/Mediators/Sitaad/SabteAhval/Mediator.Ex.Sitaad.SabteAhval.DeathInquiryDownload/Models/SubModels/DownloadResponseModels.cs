using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.SabteAhval.DeathInquiryDownload.Models.SubModels
{
    public class DownloadResponse
    {
        [JsonProperty("result")]
        public DownloadResult DownloadResult { get; set; }
    }
}
