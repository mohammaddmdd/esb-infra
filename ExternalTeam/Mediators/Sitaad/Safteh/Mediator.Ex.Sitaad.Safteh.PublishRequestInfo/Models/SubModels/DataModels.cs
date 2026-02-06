using Mediator.Ex.Sitaad.Safteh.PublishRequestInfo.Models.SubModels;
using Newtonsoft.Json;
using System;

namespace Mediator.Ex.Sitaad.Safteh.PublishRequestInfo.Models
{
    public class Data
    {
        [JsonProperty("result")]
        public InnerResponseResult Result { get; set; }

        [JsonProperty("status")]
        public Status Status { get; set; }
    }

    public class InnerData
    {
        [JsonProperty("resCode")]
        public string ResponseCode { get; set; }

        [JsonProperty("resMessage")]
        public string ResponseMessage { get; set; }

        [JsonProperty("info")]
        public Info Info { get; set; }
    }
}
