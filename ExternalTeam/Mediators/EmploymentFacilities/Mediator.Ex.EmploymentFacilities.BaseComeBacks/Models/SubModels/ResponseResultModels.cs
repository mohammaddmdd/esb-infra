using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.EmploymentFacilities.BaseComeBacks.Models.SubModels
{
    public class ResponseResult
    {
        [JsonProperty("data")]
        public List<ComeBackResponse> Data { get; set; }

        [JsonProperty("errorMsg")]
        public string ErrorMessage { get; set; }

        [JsonProperty("errorCode")]
        public long? ErrorCode { get; set; }
    }
}
