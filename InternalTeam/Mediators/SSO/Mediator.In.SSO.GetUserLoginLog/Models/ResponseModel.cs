using Newtonsoft.Json;

namespace Mediator.In.SSO.GetUserLoginLog.Models
{
    public class ResponseModel
    {
        [JsonProperty("successful")]
        public string Successful { get; set; }

        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("time")]
        public string Time { get; set; }
        
        [JsonProperty("loginLogs")]
        public List<LoginLog> LoginLogs { get; set; }

        [JsonProperty("additionalData")]
        public List<AdditionalData> AdditionalData { get; set; }
    }

    public class LoginLog
    {
        [JsonProperty("address")]
        public string Address { get; set; }

        [JsonProperty("state")]
        public string State { get; set; }

        [JsonProperty("time")]
        public string Time { get; set; }
    }

    public class AdditionalData 
    {
        [JsonProperty("paramPath")]
        public string ParamPath { get; set; }

        [JsonProperty("paramName")]
        public string ParamName { get; set; }

        [JsonProperty("paramDesc")]
        public string ParamDesc { get; set; }
    }
}
