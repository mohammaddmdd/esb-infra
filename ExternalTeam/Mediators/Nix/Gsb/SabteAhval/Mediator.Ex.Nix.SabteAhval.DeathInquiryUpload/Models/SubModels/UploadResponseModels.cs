using Newtonsoft.Json;

namespace Mediator.Ex.Nix.SabteAhval.DeathInquiryUpload.Models.SubModels
{
    public class UploadResponse
    {
        [JsonProperty("result")]
        public string Result { get; set; }

        [JsonProperty("serviceStatus")]
        public List<ServiceStatus> ServiceStatus { get; set; }
    }
}
