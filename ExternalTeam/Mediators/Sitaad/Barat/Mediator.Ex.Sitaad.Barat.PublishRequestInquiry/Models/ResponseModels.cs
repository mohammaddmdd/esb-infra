using Newtonsoft.Json;
using Mediator.Ex.Sitaad.Barat.PublishRequestInquiry.SubModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.Ex.Sitaad.Barat.PublishRequestInquiry.Models
{
    public class Response
    {
        [JsonProperty("result")]
        public ResponseResult Result { get; set; }

        [JsonProperty("status")]
        public Status Status { get; set; }
    }
}
