using Newtonsoft.Json;

namespace Mediator.In.SSO.StatusModificationCustomer.Models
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
        public long Time { get; set; }

        [JsonProperty("additionalData")]
        public List<AdditionalData> AdditionalData { get; set; }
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
