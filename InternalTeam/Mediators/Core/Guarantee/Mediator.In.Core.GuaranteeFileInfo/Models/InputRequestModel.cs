using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;

namespace Mediator.In.Core.GuaranteeFileInfo.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string MainCustomerNumber { get; set; }
        public string CustomerNumbers { get; set; }
        public List<Guarantor> Guarantors { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string GuaranteeTypeCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string CurrencySwiftCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        public long EconomicalSectionId { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int Duration { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString")]
        public string Cost { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString")]
        public string CashPercentage { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;")]
        public string CashDepositCurrencySwiftCode { get; set; }

        public string MainCustomerDepositNumber { get; set; }
        public string GrantConditionTitle { get; set; }
        public int? GracePeriod { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string PreferredRate { get; set; }
    }
    public class Guarantor
    {
        public string GuarantorCustomerNumber { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string GuarantorPercentage { get; set; }
    }
}
