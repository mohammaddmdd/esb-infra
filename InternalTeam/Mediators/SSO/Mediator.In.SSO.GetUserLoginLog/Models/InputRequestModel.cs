using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.SSO.GetUserLoginLog.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        public string UserName { get; set; }
        public string AccountType { get; set; }
        
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string LoginMethodSubType { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString")]
        public string Size { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string Page { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;DateTime(yyyy/MM/dd HH:mm:ss.fff)")]
        public string StartDate { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "DateTime(yyyy/MM/dd HH:mm:ss.fff)")]
        public string EndDate { get; set; }

    }
}
