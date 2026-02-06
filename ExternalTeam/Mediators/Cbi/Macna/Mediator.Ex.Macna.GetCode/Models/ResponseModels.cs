using Mediator.Ex.Macna.GetCode.Models.SubModels;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.Macna.GetCode.Models
{
    public class Response
    {
        [JsonProperty("status")]
        public int? Status { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }
    }

    public class SuccessResponse : Response
    {
        [JsonProperty("result")]
        public ResultResponse Result { get; set; }
    }

    public class UnSuccessResponse : Response
    {
        [JsonProperty("result")]
        public List<UnsuccessResultResponse> Result { get; set; }
    }

}
