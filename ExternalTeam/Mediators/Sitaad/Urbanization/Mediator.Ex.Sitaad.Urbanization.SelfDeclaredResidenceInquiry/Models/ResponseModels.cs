using Mediator.Ex.Sitaad.Urbanization.SelfDeclaredResidenceInquiry.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Urbanization.SelfDeclaredResidenceInquiry.Models
{
    public class Response
    {
        [JsonProperty("result")]
        public ResultResponse Result { get; set; }

        [JsonProperty("status")]
        public Status Status { get; set; }
    }
}
