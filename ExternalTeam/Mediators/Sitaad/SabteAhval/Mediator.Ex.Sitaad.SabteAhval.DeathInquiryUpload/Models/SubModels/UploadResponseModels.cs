using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.SabteAhval.DeathInquiryUpload.Models.SubModels
{
    public class UploadResponse
    {
        [JsonProperty("result")]
        public string Result { get; set; }
    }
}
