using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;

namespace Mediator.In.ModernBanking.CreateMandate.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString")]
        public string CampaignUniqueNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string DepositNumber { get; set; }

        public string ClientRequestId { get; set; }

        public List<Limitation> Limitations { get; set; }
    }

    public class Limitation
    {
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string Value { get; set; }

        public byte? ActionType { get; set; }

        public byte? PeriodType { get; set; }

        public byte? ValueType { get; set; }
    }
}

