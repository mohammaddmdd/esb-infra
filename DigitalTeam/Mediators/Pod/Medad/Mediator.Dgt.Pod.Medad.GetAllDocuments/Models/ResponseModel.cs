using Mediator.Dgt.Pod.Medad.GetAllDocuments.Models.ResponseModels;
using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Medad.GetAllDocuments.Models
{
    public class Response
    {
        [JsonProperty("data")]
        public ResponseData Data { get; set; }

        [JsonProperty("code")]
        public long? Code { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("referenceNumber")]
        public string ReferenceNumber { get; set; }

        [JsonProperty("error")]
        public List<ResponseError> Error { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

    }
}
