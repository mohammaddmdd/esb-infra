using Mediator.Ex.Sitaad.QoveGhazaeiye.ClearanceInquiry.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.QoveGhazaeiye.ClearanceInquiry.Models
{
    public class Response
    {
        [JsonProperty("result")]
        public ResultResponse Result { get; set; }

        [JsonProperty("status")]
        public Status Status { get; set; }
    }
}
