using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Refahi.DownloadPrivateFile.Models.SubModels
{
    public class Data
    {
        [JsonProperty("fileId")]
        public string FileId { get; set; }

        [JsonProperty("privatefile")]
        public string PrivateFile { get; set; }
    }
}
