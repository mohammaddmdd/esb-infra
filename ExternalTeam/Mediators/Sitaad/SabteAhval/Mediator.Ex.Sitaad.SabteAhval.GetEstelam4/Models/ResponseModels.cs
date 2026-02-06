
using Mediator.Ex.Sitaad.SabteAhval.GetEstelam4.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.SabteAhval.GetEstelam4.Models
{
    public class Response
    {
        [JsonProperty("result")]
        public InquiryResult Result { get; set; }

        [JsonProperty("status")]
        public Status Status { get; set; }
    }   
}
