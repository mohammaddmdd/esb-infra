using Newtonsoft.Json;
using Mediator.Ex.EmploymentFacilities.BaseFacilityTypes.Models.SubModels;

namespace Mediator.Ex.EmploymentFacilities.BaseFacilityTypes.Models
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
    }
}
