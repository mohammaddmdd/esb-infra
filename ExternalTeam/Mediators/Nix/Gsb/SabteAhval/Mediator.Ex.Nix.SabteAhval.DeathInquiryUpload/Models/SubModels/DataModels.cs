using Newtonsoft.Json;

namespace Mediator.Ex.Nix.SabteAhval.DeathInquiryUpload.Models.SubModels
{
    public class Data
    {
        [JsonProperty("uploadResponse")]
        public UploadResponse UploadResponse { get; set; }

        [JsonProperty("Fault")]
        public Fault Fault { get; set; }
    }
}
