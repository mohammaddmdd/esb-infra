using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.Ex.Sitaad.Safteh.GuaranteeRequest.Models.SubModels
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
