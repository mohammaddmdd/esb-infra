using Newtonsoft.Json;

namespace Mediator.Ex.Samat.Relationships.Models.SubModels
{
    public class ResponseResult
    {        
        [JsonProperty("query2_2")]
        public List<RealPersonResponse> RealPeople { get; set; }

        [JsonProperty("query2_3")]
        public LegalPersonResponse LegalPerson { get; set; }
    }
}
