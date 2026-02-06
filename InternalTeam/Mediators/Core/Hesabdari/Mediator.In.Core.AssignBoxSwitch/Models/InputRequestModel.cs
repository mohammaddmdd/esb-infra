using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;

namespace Mediator.In.Core.AssignBoxSwitch.Models
{
    public interface IRequestBody { }
    public class InputRequestModel : IRequestBody
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string UserId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Password { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)")]
        public string ExpirationDate { get; set; }

        public string BranchId { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)")]
        public string UserGroupExpDate { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string CurrencyId { get; set; }

        [JsonProperty(Required = Required.Always)]       
        public List<string> Currencies { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string InsuranceAmount { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string WithdrawCeilAmount { get; set; }
    }
}
