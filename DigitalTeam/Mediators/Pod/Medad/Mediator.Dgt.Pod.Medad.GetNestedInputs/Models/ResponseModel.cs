using Mediator.Dgt.Pod.Medad.GetNestedInputs.Models.ResponseModels;
using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Medad.GetNestedInputs.Models
{
    internal class Response
    {
        [JsonProperty("code")]
        public long? Code { get; set; }

        [JsonProperty("error")]
        public List<ResponseErrorModel> Error { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("referenceNumber")]
        public string ReferenceNumber { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("data")]
        public ResponseData Data { get; set; }
    }
}
