using Newtonsoft.Json;

namespace Mediator.Ex.EmploymentFacilities.Token.Models.SubModels
{
    public class ResponseResult
    {
        [JsonProperty("errorMsg")]
        public string ErrorMessage { get; set; }

        [JsonProperty("errorCode")]
        public int? ErrorCode { get; set; }

        [JsonProperty("data")]
        public Data Data { get; set; }
    }
}
