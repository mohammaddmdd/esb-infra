using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Medad.DocumentPreview.Models.ResponseModels
{
    public class ResponseData
    {
        [JsonProperty("base64")]
        public string File { get; set; }
    }
}
