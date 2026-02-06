using Mediator.Ex.EmploymentFacilities.BaseBankBranches.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.Ex.EmploymentFacilities.BaseBankBranches.Models
{
    public class Response
    {
        [JsonProperty("result")]
        public ResponseResult Result { get; set; }

        [JsonProperty("isSuccess")]
        public bool? IsSuccess { get; set; }

        [JsonProperty("statusCode")]
        public long? StatusCode { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("jsonValidation")]
        public string JsonValidation { get; set; }
    }
}
