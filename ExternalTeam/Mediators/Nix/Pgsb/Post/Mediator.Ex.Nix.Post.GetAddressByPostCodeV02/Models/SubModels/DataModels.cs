using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.Nix.Post.GetAddressByPostCodeV02.Models.SubModels
{
    public class Data
    {
        [JsonProperty("ResCode")]
        public long? ResCode { get; set; }

        [JsonProperty("ResMsg")]
        public string ResMsg { get; set; }

        [JsonProperty("Data")]
        public List<ResponseData> ResponseData { get; set; }

        [JsonProperty("serviceStatus")]
        public List<ServiceStatus> ServiceStatus { get; set; }
    }
}
