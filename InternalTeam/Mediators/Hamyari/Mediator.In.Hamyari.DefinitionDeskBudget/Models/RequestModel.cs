using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Hamyari.DefinitionDeskBudget.Models
{
    public class RequestModel
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;PDateTime(yyyy/MM/dd)")]
        public string ExpireDate { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;DateTime(HH:mm:ss)")]
        public string ExpireTime { get; set; }

        private string description;

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Description
        {
            get => description;
            set => description = string.IsNullOrEmpty(value) ? null : value;
        }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string DeskCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        public decimal Amount { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string LoanTypeCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string BankerCode { get; set; }
    }
}
