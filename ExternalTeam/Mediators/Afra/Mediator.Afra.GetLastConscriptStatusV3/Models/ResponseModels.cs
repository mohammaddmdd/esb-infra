using Newtonsoft.Json;

namespace Mediator.Afra.GetLastConscriptStatusV3.Models
{
    public class BaseResponse 
    {}
    public class Response : BaseResponse
    {
        [JsonProperty("result")]
        public string Result { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("expirationDate")]
        public string ExpirationDate { get; set; }

        [JsonProperty("errorCode")]
        public string ErrorCode { get; set; }

        [JsonProperty("errorMessage")]
        public string ErrorMessage { get; set; }
    }

    public class FailedResponse : BaseResponse
    {
        [JsonProperty("code")]
        public long? Code { get; set; }

        [JsonProperty("msg")]
        public string Message { get; set; }
    }
  
}
