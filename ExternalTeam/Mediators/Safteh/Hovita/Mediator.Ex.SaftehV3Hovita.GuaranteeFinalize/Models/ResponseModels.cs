using Mediator.Ex.SaftehV3Hovita.GuaranteeFinalize.Models.SubModels;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.Ex.SaftehV3Hovita.GuaranteeFinalize.Models
{
    public class Response
    {
        [JsonProperty("resMessage")]
        public string ResMessage { get; set; }

        [JsonProperty("resCode")]
        public long? ResCode { get; set; }

        [JsonProperty("info")]
        public Info Info { get; set; }
    }
}
