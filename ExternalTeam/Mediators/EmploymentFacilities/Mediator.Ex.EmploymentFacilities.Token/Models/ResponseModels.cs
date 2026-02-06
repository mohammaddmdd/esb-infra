using Mediator.Ex.EmploymentFacilities.Token.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.Ex.EmploymentFacilities.Token.Models
{
    internal class Response
    {
        [JsonProperty("result")]
        public ResponseResult Result { get; set; }

        [JsonProperty("isSuccess")]
        public bool? IsSuccess { get; set; }

        [JsonProperty("statusCode")]
        public int? StatusCode { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("jsonValidation")]
        public string JsonValidation { get; set; }
    }
}
