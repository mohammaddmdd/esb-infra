using Mediator.Ex.Nix.Fida.GetLegalPerson.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.Ex.Nix.Fida.GetLegalPerson.Models
{
    public class Response
    {
        [JsonProperty("result")]
        public ResponseResult Result { get; set; }

        [JsonProperty("status")]
        public Status Status { get; set; }
    }
}
