using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.SabteAsnad.InquiryTopManager.Models.SubModels
{
    public class ResponseResult
    {
        [JsonProperty("Successful")]
        public bool? Successful { get; set; }

        [JsonProperty("Message")]
        public string Message { get; set; }

        [JsonProperty("No")]
        public string No { get; set; }

        [JsonProperty("Description")]
        public string Description { get; set; }

        [JsonProperty("Code")]
        public string Code { get; set; }        
    }
}
