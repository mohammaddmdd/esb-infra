using Newtonsoft.Json;
using Mediator.Ex.EmploymentFacilities.BaseWebServiceChanged.Models.SubModels;

namespace Mediator.Ex.EmploymentFacilities.BaseWebServiceChanged.Models
{
    public class Response
    {
        [JsonProperty("result")]
        public ResponseResult Result { get; set; }

        [JsonProperty("statusCode")]
        public long? StatusCode { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("isSuccess")]
        public bool? IsSuccess { get; set; }

        [JsonProperty("jsonValidation")]
        public string JsonValidation { get; set; }
    }
}
