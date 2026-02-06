using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;

namespace Mediator.Hamyari.RequestOpenDeposit
{
    class RequestModel
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string HamyarCode { get; set; }
        [JsonProperty(Required = Required.Always)]
        public int DepositTypeCode { get; set; }
        [JsonProperty(Required = Required.Always)] 
        public int Amount { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string Deposit { get; set; }
        public string ProjectCode { get; set; }
        public List<string> CustomerNumbers { get; set; }
        public List<IncapableCustomerInputModel> IncapableCustomerInputModels { get; set; }
        public List<string> IncapableWithdrawToolsTypes { get; set; }
    }

    public class IncapableCustomerInputModel
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString")]
        public string Number { get; set; }
        [JsonProperty(Required = Required.Always)]
        public int RelationType { get; set; }

        [JsonProperty(Required = Required.Always)]
        public double Portion { get; set; }

    }
}

