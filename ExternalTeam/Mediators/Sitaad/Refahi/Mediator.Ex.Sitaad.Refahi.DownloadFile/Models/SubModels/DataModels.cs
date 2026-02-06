using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Refahi.DownloadFile.Models.SubModels
{
    public class Data
    {
        [JsonProperty("files")]
        public List<FileResponse> Files { get; set; }
    }
}
