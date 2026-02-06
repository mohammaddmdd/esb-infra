using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.EmploymentFacilities.BaseWebServiceChanged.Models.SubModels
{
    public class ResponseResult
    {
        [JsonProperty("errorMsg")]
        public string ErrorMessage { get; set; }

        [JsonProperty("errorCode")]
        public long? ErrorCode { get; set; }

        [JsonProperty("data")]
        public List<ServiceChangeInfoResponse> Data { get; set; }
    }
}
