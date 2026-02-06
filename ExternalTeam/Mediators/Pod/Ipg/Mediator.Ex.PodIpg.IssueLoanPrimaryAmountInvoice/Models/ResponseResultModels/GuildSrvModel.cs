using Newtonsoft.Json;

namespace Mediator.Ex.PodIpg.IssueLoanPrimaryAmountInvoice.Models.ResponseResultModels
{
    public class ResponseGuildSrv
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("code")]
        public string Code { get; set; }
        
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("imageInfo")]
        public ResponseImageInfoSrv ImageInfo { get; set; }

        [JsonProperty("selected")]
        public bool? Selected { get; set; }
    }
}
