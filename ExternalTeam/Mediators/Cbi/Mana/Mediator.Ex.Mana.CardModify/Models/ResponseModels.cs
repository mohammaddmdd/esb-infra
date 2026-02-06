using Mediator.Ex.Mana.CardModify.Models.SubModels;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.Mana.CardModify.Models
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
        public SuccessResultResponse Result { get; set; }
    }
    public class UnsuccessResponse : Response
    {
        [JsonProperty("result")]
        public List<UnsuccessResultResponse> Result { get; set; }
    }
}
