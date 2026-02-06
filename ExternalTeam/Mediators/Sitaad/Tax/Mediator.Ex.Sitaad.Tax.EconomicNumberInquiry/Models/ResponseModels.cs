using Mediator.Ex.Sitaad.Tax.EconomicNumberInquiry.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Tax.EconomicNumberInquiry.Models
{
    public class Response
    {
        [JsonProperty("result")]
        public ResultEntityResponse Result { get; set; }

        [JsonProperty("status")]
        public ResultStatusResponse Status { get; set; }
    }
}
