using Newtonsoft.Json;

namespace Mediator.In.ModernBanking.GetPublicDepositByNumber.Models
{

    public class ResponseModel
    {
        [JsonProperty("shebaNumber")]
        public string ShebaNumber { get; set; }

        [JsonProperty("depositNumber")]
        public string DepositNumber { get; set; }

        [JsonProperty("depositName")]
        public string DepositName { get; set; }

    }

    public class ErrorResponseModel
    {

       [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }
    }

    

}
