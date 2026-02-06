using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Pichak.DynamicInfoInquiry
{
    public class PichakSuccessResponse
    {
        [JsonProperty("holders")]
        public List<Holder> Holders { get; set; }
    }

    public class Holder
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("idCode")]
        public string IdCode { get; set; }

        [JsonProperty("idType")]
        public int IdType { get; set; }
    }
}
