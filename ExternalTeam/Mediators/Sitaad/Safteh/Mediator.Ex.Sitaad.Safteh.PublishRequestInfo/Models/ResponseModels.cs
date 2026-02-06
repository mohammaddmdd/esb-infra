using Mediator.Ex.Sitaad.Safteh.PublishRequestInfo.Models.SubModels;
using Newtonsoft.Json;
using System;

namespace Mediator.Ex.Sitaad.Safteh.PublishRequestInfo.Models
{
    public class Response
    {
        [JsonProperty("result")]
        public ResponseResult Result { get; set; }

        [JsonProperty("status")]
        public Status Status { get; set; }
    }

}
