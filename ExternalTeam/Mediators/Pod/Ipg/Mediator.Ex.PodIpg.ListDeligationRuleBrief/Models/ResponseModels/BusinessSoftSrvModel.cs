using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.PodIpg.ListDeligationRuleBrief.Models.ResponseModels
{
    public class BusinessSoftSrv
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("imageInfo")]
        public ImageInfoSrv ImageInfo { get; set; }

        [JsonProperty("image")]
        public string Image { get; set; }

        [JsonProperty("numOfProducts")]
        public long? NumOfProducts { get; set; }

        [JsonProperty("rate")]
        public RateSrv Rate { get; set; }

        [JsonProperty("sheba")]
        public string Sheba { get; set; }

        [JsonProperty("phone")]
        public string Phone { get; set; }

        [JsonProperty("serviceCallName")]
        public string ServiceCallName { get; set; }

        [JsonProperty("ssoId")]
        public string SsoId { get; set; }
    }
}
