using Mediator.Dgt.Erp.Hrm.GetPodFormPersonnelInformation.Models.ResponseModels;
using Newtonsoft.Json;

namespace Mediator.Dgt.Erp.Hrm.GetPodFormPersonnelInformation.Models
{
    public class Response
    {
        [JsonProperty("success")]
        public bool? Success { get; set; }

        [JsonProperty("data")]
        public List<ResponsePersonnelInformation> Data { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("logIdentity")]
        public string LogIdentity { get; set; }
    }
}
