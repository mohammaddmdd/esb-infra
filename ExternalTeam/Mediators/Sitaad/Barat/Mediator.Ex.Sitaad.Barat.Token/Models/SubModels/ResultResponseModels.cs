using System.Collections.Generic;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.Linq;
using System.Text;
using System;

namespace Mediator.Ex.Sitaad.Barat.Token.Models.SubModels
{
    public class ResultResponse
    {
        [JsonProperty("data")]
        public Data Data { get; set; }

        [JsonProperty("status")]
        public Status Status { get; set; }
    }

    public class InnerResultResponse
    {
        [JsonProperty("data")]
        public InnerData Data { get; set; }

        [JsonProperty("status")]
        public Status Status { get; set; }
    }
}
